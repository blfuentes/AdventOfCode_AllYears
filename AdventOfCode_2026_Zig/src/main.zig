const std = @import("std");
const Io = std.Io;

const utils = @import("utilities.zig");

const day01 = @import("day01/day01.zig");
const day02 = @import("day02/day02.zig");
const day03 = @import("day03/day03.zig");
const day04 = @import("day04/day04.zig");
const day05 = @import("day05/day05.zig");
const day06 = @import("day06/day06.zig");
const day07 = @import("day07/day07.zig");
const day08 = @import("day08/day08.zig");

const AdventOfCode_2026_Zig = @import("AdventOfCode_2026_Zig");

// In order to do I/O operations need an `Io` instance.

pub fn main(init: std.process.Init) !void {
    const io = init.io;

    std.debug.print("Advent of Code 2026 - Zig\n", .{});

    // Day 01
    utils.assureContent(init, 2026, 1);
    var start = Io.Clock.awake.now(io);
    const day01_part1 = try day01.part1(init);
    printResult(1, 1, day01_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day01_part2 = try day01.part2(init);
    printResult(1, 2, day01_part2, start.untilNow(io, .awake));

    // Day 02
    utils.assureContent(init, 2026, 2);
    start = Io.Clock.awake.now(io);
    const day02_part1 = try day02.part1(init);
    printResult(2, 1, day02_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day02_part2 = try day02.part2(init);
    printResult(2, 2, day02_part2, start.untilNow(io, .awake));

    // Day 03
    utils.assureContent(init, 2026, 3);
    start = Io.Clock.awake.now(io);
    const day03_part1 = try day03.part1(init);
    printResult(3, 1, day03_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day03_part2 = try day03.part2(init);
    printResult(3, 2, day03_part2, start.untilNow(io, .awake));

    // Day 04
    utils.assureContent(init, 2026, 4);
    start = Io.Clock.awake.now(io);
    const day04_part1 = try day04.part1(init);
    printResult(4, 1, day04_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day04_part2 = try day04.part2(init);
    printResult(4, 2, day04_part2, start.untilNow(io, .awake));

    // Day 05
    utils.assureContent(init, 2026, 5);
    start = Io.Clock.awake.now(io);
    const day05_part1 = try day05.part1(init);
    printResult(5, 1, day05_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day05_part2 = try day05.part2(init);
    printResult(5, 2, day05_part2, start.untilNow(io, .awake));

    // Day 06
    utils.assureContent(init, 2026, 6);
    start = Io.Clock.awake.now(io);
    const day06_part1 = try day06.part1(init);
    printResult(6, 1, day06_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day06_part2 = try day06.part2(init);
    printResult(6, 2, day06_part2, start.untilNow(io, .awake));

    // Day 07
    utils.assureContent(init, 2026, 7);
    start = Io.Clock.awake.now(io);
    const day07_part1 = try day07.part1(init);
    defer init.gpa.free(day07_part1);
    printStringResult(7, 1, day07_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day07_part2 = try day07.part2(init);
    printResult(7, 2, day07_part2, start.untilNow(io, .awake));

    // Day 08
    utils.assureContent(init, 2026, 8);
    start = Io.Clock.awake.now(io);
    const day08_part1 = try day08.part1(init);
    defer init.gpa.free(day08_part1);
    printStringResult(8, 1, day08_part1, start.untilNow(io, .awake));

    start = Io.Clock.awake.now(io);
    const day08_part2 = try day08.part2(init);
    defer init.gpa.free(day08_part2);
    printStringResult(8, 2, day08_part2, start.untilNow(io, .awake));

    // Stdout is for the actual output of your application, for example if you
    // are implementing gzip, then only the compressed bytes should be sent to
    // stdout, not any debugging messages.
    var stdout_buffer: [1024]u8 = undefined;
    var stdout_file_writer: Io.File.Writer = .init(.stdout(), io, &stdout_buffer);
    const stdout_writer = &stdout_file_writer.interface;

    try AdventOfCode_2026_Zig.printAnotherMessage(stdout_writer);

    try stdout_writer.flush(); // Don't forget to flush!
}

fn printResult(day: u8, part: u8, result: i32, duration: Io.Duration) void {
    const total_micros: u64 = @intCast(duration.toMicroseconds());
    const minutes = @divTrunc(total_micros, 60_000_000);
    const seconds = @divTrunc(@mod(total_micros, 60_000_000), 1_000_000);
    const millis = @divTrunc(@mod(total_micros, 1_000_000), 1_000);
    const micros = @mod(total_micros, 1_000);

    std.debug.print("Final result day {d:0>2} part {d}: {d} in {d:0>2}:{d:0>2}:{d:0>3}:{d:0>3}\n", .{
        day, part, result, minutes, seconds, millis, micros,
    });
}

fn printStringResult(day: u8, part: u8, result: []const u8, duration: Io.Duration) void {
    const total_micros: u64 = @intCast(duration.toMicroseconds());
    const minutes = @divTrunc(total_micros, 60_000_000);
    const seconds = @divTrunc(@mod(total_micros, 60_000_000), 1_000_000);
    const millis = @divTrunc(@mod(total_micros, 1_000_000), 1_000);
    const micros = @mod(total_micros, 1_000);

    std.debug.print("Final result day {d:0>2} part {d}: {s} in {d:0>2}:{d:0>2}:{d:0>3}:{d:0>3}\n", .{
        day, part, result, minutes, seconds, millis, micros,
    });
}
