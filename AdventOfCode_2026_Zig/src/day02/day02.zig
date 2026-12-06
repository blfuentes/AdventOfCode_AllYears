const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day02/test_input_02.txt";
const path = "src/day02/day02.txt";

const pattern = "roygbv";
const sortPattern = "rvbgyo";

fn ascSort(_: void, a: u8, b: u8) bool {
    const posA = std.mem.findScalar(u8, sortPattern, a) orelse sortPattern.len;
    const posB = std.mem.findScalar(u8, sortPattern, b) orelse sortPattern.len;

    return posA < posB;
}

fn parseContent(init: std.process.Init) ![]u8 {
    const line = utilities.readFileAsLine(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return line;
}

pub fn part1(init: std.process.Init) !i32 {
    const instructions = try parseContent(init);
    defer init.gpa.free(instructions);

    var traveling: i32 = 0;
    var currentIdx: i32 = 0;

    const length: i32 = @intCast(pattern.len);
    for (instructions) |c| {
        if (std.mem.findScalar(u8, pattern, c)) |pos| {
            const index: i32 = @intCast(pos);
            if (index > currentIdx) {
                traveling += index - currentIdx;
            } else {
                traveling += length - (currentIdx - index);
            }
            currentIdx = index;
        }
    }

    return traveling;
}

pub fn part2(init: std.process.Init) !i32 {
    const instructions = try parseContent(init);
    defer init.gpa.free(instructions);

    var traveling: i32 = 0;
    var currentIdx: i32 = 0;

    const length: i32 = @intCast(pattern.len);
    std.sort.pdq(u8, instructions, {}, ascSort);

    for (instructions) |c| {
        if (std.mem.findScalar(u8, pattern, c)) |pos| {
            const index: i32 = @intCast(pos);
            if (index > currentIdx) {
                traveling += index - currentIdx;
            } else {
                traveling += length - (currentIdx - index);
            }
            currentIdx = index;
        }
    }

    return traveling;
}
