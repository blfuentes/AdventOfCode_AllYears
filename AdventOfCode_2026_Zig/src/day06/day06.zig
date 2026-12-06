const std = @import("std");

const Regex = @import("regex").Regex;

const utilities = @import("../utilities.zig");

const print = std.debug.print;

const path = "src/day06/test_input_06.txt";
// const path = "src/day06/day06.txt";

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
    // defer {
    //     var it = connections.valueIterator();
    //     while (it.next()) |list| {
    //         list.deinit(allocator);
    //     }
    //     // connections.deinit(); // do not deinit here, return it instead
    // }

    // regex
    var regex = try Regex.compile(allocator, "\\d+");
    defer regex.deinit();

    for (lines.items) |line| {
        const matches = try regex.findAll(allocator, line);

        var key: i32 = 0;
        for (matches, 0..) |*m, i| {
            var mut_m = m;
            mut_m.deinit(allocator);
            const id: i32 = try std.fmt.parseInt(i32, mut_m.slice, 10);

            if (i == 0) {
                key = id;
                if (connections.get(key) == null) {
                    // const conns = std.ArrayList(i32).init(allocator);
                    // defer conns.deinit(allocator);
                    try addValue(&connections, allocator, key, null);
                }
            } else {
                try addValue(&connections, allocator, key, id);
                try addValue(&connections, allocator, id, key);
            }
        }
        allocator.free(matches);
    }
    return connections;
}

const Node = struct { id: i32, distance: i32 };

fn sumDistances(init: std.process.Init, connections: std.AutoHashMap(i32, std.ArrayList(i32)), start: i32) !i32 {
    const io = init.io;
    const allocator = init.gpa;
    var total_distance: i32 = 0;

    var visited = std.AutoHashMap(i32, void).init(allocator);
    visited.deinit();

    var queue_buffer: [4096]Node = undefined;
    // defer allocator.free(queue_buffer);

    var toCheck = std.Io.Queue(Node).init(&queue_buffer);
    var current: Node = Node{ .id = start, .distance = 0 };
    try toCheck.putOne(io, current);

    while (toCheck.capacity() > 0) {
        current = try toCheck.getOne(io);
        total_distance += current.distance;
        try visited.put(current.id, {});
        const conns: std.ArrayList(i32) = connections.get(current.id).?;
        for (conns.items) |c| {
            if (visited.get(c) == null) {
                current = Node{ .id = c, .distance = current.distance + 1 };
                try visited.put(c, {});
                try toCheck.putOne(io, current);
            }
        }
    }

    // toCheck.

    return total_distance;
}

pub fn part1(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    const connections = try buildConnections(init, lines);
    defer {
        var it = connections.valueIterator();
        while (it.next()) |list| {
            list.deinit(init.gpa);
        }
        // connections.deinit();
    }

    const distance = try sumDistances(init, connections, 6);

    return distance;
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    return @intCast(lines.items.len);
}
