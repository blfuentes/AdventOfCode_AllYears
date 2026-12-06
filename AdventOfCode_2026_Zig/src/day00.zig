const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

const path = "src/day00/test_input_00.txt";
// const path = "src/day0/day00.txt";

fn parseContent(init: std.process.Init) !std.ArrayList([]const u8) {
    const lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return lines;
}

pub fn part1(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    return @intCast(lines.items.len);
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    return @intCast(lines.items.len);
}
