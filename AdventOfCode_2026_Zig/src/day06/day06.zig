const std = @import("std");

const Regex = @import("regex").Regex;

const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day06/test_input_06.txt";
const path = "src/day06/day06.txt";

fn addValue(map: *std.AutoHashMap(i32, std.ArrayList(i32)), allocator: std.mem.Allocator, key: i32, value: ?i32) !void {
    const gop = try map.getOrPut(key);

    if (!gop.found_existing) {
        gop.value_ptr.* = std.ArrayList(i32).empty;
    }

    if (value != null)
        try gop.value_ptr.append(allocator, value.?);
}

fn parseContent(init: std.process.Init) !std.ArrayList([]const u8) {
    const lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };

    return lines;
}

fn buildConnections(init: std.process.Init, lines: std.ArrayList([]const u8)) !std.AutoHashMap(i32, std.ArrayList(i32)) {
    const allocator = init.gpa;

    // hashmap
    var connections = std.AutoHashMap(i32, std.ArrayList(i32)).init(allocator);
    errdefer {
        var it = connections.valueIterator();
        while (it.next()) |list| list.deinit(allocator);
        connections.deinit();
    }

    // regex
    var regex = try Regex.compile(allocator, "\\d+");
    defer regex.deinit();

    for (lines.items) |line| {
        const matches = try regex.findAll(allocator, line);
        defer {
            for (matches) |*match| match.deinit(allocator);
            allocator.free(matches);
        }

        var key: i32 = 0;
        for (matches, 0..) |m, i| {
            const id: i32 = try std.fmt.parseInt(i32, m.slice, 10);

            if (i == 0) {
                key = id;
                if (connections.get(key) == null) {
                    try addValue(&connections, allocator, key, null);
                }
            } else {
                try addValue(&connections, allocator, key, id);
                try addValue(&connections, allocator, id, key);
            }
        }
    }
    return connections;
}

const Node = struct { id: i32, distance: i32 };

fn sumDistances(allocator: std.mem.Allocator, connections: std.AutoHashMap(i32, std.ArrayList(i32)), start: i32, min: i32, visited: []bool, queue: *std.ArrayList(Node)) !i32 {
    var total_distance: i32 = 0;

    @memset(visited, false);
    queue.clearRetainingCapacity();
    try queue.append(allocator, Node{ .id = start, .distance = 0 });
    visited[@intCast(start)] = true;

    var front: usize = 0;
    while (front < queue.items.len and min > total_distance) {
        const current = queue.items[front];
        front += 1;

        total_distance += current.distance;

        const conns = connections.get(current.id).?;
        for (conns.items) |c| {
            const index: usize = @intCast(c);
            if (!visited[index]) {
                visited[index] = true;
                try queue.append(allocator, .{
                    .id = c,
                    .distance = current.distance + 1,
                });
            }
        }
    }

    return total_distance;
}

pub fn part1(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var connections = try buildConnections(init, lines);
    defer {
        var it = connections.valueIterator();
        while (it.next()) |list| {
            list.deinit(init.gpa);
        }
        connections.deinit();
    }

    var centerPoint: i32 = -1;
    var minDistance: i32 = std.math.maxInt(i32);

    var maxId: usize = 0;
    var it = connections.keyIterator();
    while (it.next()) |n| {
        maxId = @max(maxId, @as(usize, @intCast(n.*)));
    }
    const visited = try init.gpa.alloc(bool, maxId + 1);
    defer init.gpa.free(visited);
    var queue: std.ArrayList(Node) = .empty;
    defer queue.deinit(init.gpa);

    it = connections.keyIterator();
    while (it.next()) |n| {
        const key = n.*;
        const distance = try sumDistances(init.gpa, connections, key, minDistance, visited, &queue);
        if (distance < minDistance) {
            minDistance = distance;
            centerPoint = key;
        }
    }

    return centerPoint;
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    return @intCast(lines.items.len);
}
