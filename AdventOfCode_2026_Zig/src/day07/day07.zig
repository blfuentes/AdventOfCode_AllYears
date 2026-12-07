const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day07/test_input_07.txt";
const path = "src/day07/day07.txt";

const Point = union(enum) { basic: Basic, reference: Reference, between: Between };

const Basic = struct { id: []const u8, x: i32, y: i32 };
const Reference = struct { id: []const u8, x: i32, y: i32, ref: []const u8 };
const Between = struct { id: []const u8, left: []const u8, right: []const u8 };

fn parseContent(init: std.process.Init, lines: std.ArrayList([]const u8)) !std.StringHashMap(Point) {
    const allocator = init.gpa;

    var locations = std.StringHashMap(Point).init(allocator);
    // defer locations.deinit();

    var parts: std.ArrayList([]const u8) = .empty;
    defer parts.deinit(allocator);
    for (lines.items) |line| {
        var it = std.mem.splitScalar(u8, line, ' ');

        parts.clearRetainingCapacity();
        while (it.next()) |part| {
            try parts.append(allocator, part);
        }

        const id = parts.items[0];
        if (parts.items.len == 4) {
            // basic type
            var numbers = std.mem.splitScalar(u8, parts.items[3], ',');
            const x = try std.fmt.parseInt(i32, numbers.next().?, 10);
            const y = try std.fmt.parseInt(i32, numbers.next().?, 10);
            const loc = Point{ .basic = Basic{ .id = id, .x = x, .y = y } };

            if (locations.get(id) == null) {
                try locations.put(id, loc);
            }
        } else if (parts.items.len == 5) {
            // reference type
            var numbers = std.mem.splitScalar(u8, parts.items[2], ',');
            const x = try std.fmt.parseInt(i32, numbers.next().?, 10);
            const y = try std.fmt.parseInt(i32, numbers.next().?, 10);
            const loc = Point{ .reference = Reference{ .id = id, .x = x, .y = y, .ref = parts.items[4] } };

            if (locations.get(id) == null) {
                try locations.put(id, loc);
            }
        } else if (parts.items.len == 6) {
            // between type
            const loc = Point{ .between = Between{ .id = id, .left = parts.items[3], .right = parts.items[5] } };

            if (locations.get(id) == null) {
                try locations.put(id, loc);
            }
        }
    }
    return locations;
}

fn findLocation(init: std.process.Init, locations: *std.StringHashMap(Point), id: []const u8) !?Point {
    const allocator = init.gpa;
    var visited = std.StringHashMap(bool).init(allocator);
    defer visited.deinit();

    var queue: std.ArrayList(Point) = .empty;
    defer queue.deinit(allocator);

    var front: usize = 0;

    const start: Point = locations.get(id).?;
    try queue.append(allocator, start);

    while (front < queue.items.len) {
        const current = queue.items[front];
        front += 1;

        switch (current) {
            .basic => continue,
            .reference => |b| {
                const ref = locations.get(b.ref).?;
                if (std.meta.activeTag(ref) == .basic) {
                    const x = b.x + ref.basic.x;
                    const y = b.y + ref.basic.y;
                    const resolved = Point{ .basic = Basic{ .id = b.id, .x = x, .y = y } };

                    try locations.put(b.id, resolved);
                } else {
                    try queue.append(allocator, ref);
                    try queue.append(allocator, current);
                }
            },
            .between => |b| {
                // left side
                const left = locations.get(b.left).?;
                var leftSet: bool = false;
                if (std.meta.activeTag(left) == .basic) {
                    leftSet = true;
                } else {
                    try queue.append(allocator, left);
                }
                // right  side
                const right = locations.get(b.right).?;
                var rightSet: bool = false;
                if (std.meta.activeTag(right) == .basic) {
                    rightSet = true;
                } else {
                    try queue.append(allocator, right);
                }

                if (!leftSet or !rightSet) {
                    try queue.append(allocator, current);
                } else {
                    const x = @divExact(left.basic.x + right.basic.x, 2);
                    const y = @divExact(left.basic.y + right.basic.y, 2);
                    const resolved = Point{ .basic = Basic{ .id = b.id, .x = x, .y = y } };
                    try locations.put(b.id, resolved);
                }
            },
        }
    }

    const result = locations.get(id).?;
    return result;
}

pub fn part1(init: std.process.Init) ![]const u8 {
    var lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }
    var locations = try parseContent(init, lines);
    defer locations.deinit();

    const shovel = try findLocation(init, &locations, "SHOVEL");

    if (shovel == null) return error.LocationNotFound;
    // print("{d},{d}", .{ shovel.?.basic.x, shovel.?.basic.y });
    const result = try std.fmt.allocPrint(init.gpa, "{d},{d}", .{ shovel.?.basic.x, shovel.?.basic.y });

    return result;
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }
    var locations = try parseContent(init, lines);
    defer locations.deinit();

    return @intCast(locations.count());
}
