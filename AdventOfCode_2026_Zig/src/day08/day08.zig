const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day08/test_input_08.txt";
const path = "src/day08/day08.txt";

fn parseContent(init: std.process.Init) !std.ArrayList([]const u8) {
    const lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return lines;
}

fn growthAtNth(n: i64) i64 {
    return @divTrunc(n * (n + 1), 2);
}

fn characterAt(seed: []const u8, pindex: i64) u8 {
    var index = pindex;
    const seedlen: i64 = @intCast(seed.len);
    while (index >= seedlen) {
        var low: i64 = 1;
        var high: i64 = 1;
        while (seedlen + growthAtNth(high) <= index) {
            high *= 2;
        }

        while (low < high) {
            const mid = low + @divTrunc(high - low, 2);
            if (seedlen + growthAtNth(mid) > index) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }

        const step = low;
        const lengthBefore = seedlen + growthAtNth(step - 1);
        const offset = index - lengthBefore;

        index = 2 * step - 2 - offset;
    }
    return seed[@intCast(index)];
}

pub fn part1(init: std.process.Init) ![]const u8 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var seed_parts = std.mem.splitSequence(u8, lines.items[0], ": ");
    _ = seed_parts.next();
    const seed = std.mem.trim(u8, seed_parts.next() orelse return error.InvalidInput, " \t\r");

    var start_parts = std.mem.splitSequence(u8, lines.items[1], ": ");
    _ = start_parts.next();
    const start_text = std.mem.trim(u8, start_parts.next() orelse return error.InvalidInput, " \t\r");
    const start = try std.fmt.parseInt(i64, start_text, 10);

    var length_parts = std.mem.splitSequence(u8, lines.items[2], ": ");
    _ = length_parts.next();
    const length_text = std.mem.trim(u8, length_parts.next() orelse return error.InvalidInput, " \t\r");
    const length = try std.fmt.parseInt(i64, length_text, 10);
    const result = try init.gpa.alloc(u8, @intCast(length));

    // defer init.gpa.free(result);
    for (0..@intCast(length)) |i| {
        result[i] = characterAt(seed, start - 1 + @as(i64, @intCast(i)));
    }

    return result;
}

pub fn part2(init: std.process.Init) ![]const u8 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var seed_parts = std.mem.splitSequence(u8, lines.items[0], ": ");
    _ = seed_parts.next();
    const seed = std.mem.trim(u8, seed_parts.next() orelse return error.InvalidInput, " \t\r");

    var start_parts = std.mem.splitSequence(u8, lines.items[1], ": ");
    _ = start_parts.next();
    const start_text = std.mem.trim(u8, start_parts.next() orelse return error.InvalidInput, " \t\r");
    const start = try std.fmt.parseInt(i64, start_text, 10);

    var length_parts = std.mem.splitSequence(u8, lines.items[2], ": ");
    _ = length_parts.next();
    const length_text = std.mem.trim(u8, length_parts.next() orelse return error.InvalidInput, " \t\r");
    const length = try std.fmt.parseInt(i64, length_text, 10);

    const result = try init.gpa.alloc(u8, @intCast(length));
    // defer init.gpa.free(result);
    for (0..@intCast(length)) |i| {
        result[i] = characterAt(seed, 100000000000000 + start - 1 + @as(i64, @intCast(i)));
    }

    return result;
}
