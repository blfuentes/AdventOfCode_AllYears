const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day04/test_input_04.txt";
const path = "src/day04/day04.txt";

fn parseContent(init: std.process.Init) !std.ArrayList([]const u8) {
    const lines = utilities.readFileAsLines(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return lines;
}

fn fetchContent(init: std.process.Init) ![]const u8 {
    const line = utilities.readFileAsLine(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return line;
}

fn miniumRequired(init: std.process.Init, input: []const u8) !i32 {
    var min: usize = 1;
    var found = false;

    while (!found) {
        const to_check = init.gpa.alloc(u8, input.len) catch |err| {
            print("cannot allocate array: {s}\n", .{@errorName(err)});
            return utilities.CustomErrors.CannotBuildSortList;
        };
        @memset(to_check, 0);
        defer init.gpa.free(to_check);

        found = true;
        for (input, 0..) |c, i| {
            if (c != '?') {
                const idx = i % min;
                if (to_check[idx] == 0) {
                    to_check[idx] = c;
                } else if (to_check[idx] != c) {
                    found = false;
                    break;
                }
            }
        }
        if (!found)
            min += 1;
    }

    return @intCast(min);
}

pub fn part1(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var result: i32 = 0;

    for (lines.items) |line| {
        result += try miniumRequired(init, line);
    }

    return result;
}

pub fn part2(init: std.process.Init) !i32 {
    const content = try fetchContent(init);
    defer init.gpa.free(content);

    const cleaned = init.gpa.alloc(u8, content.len) catch |err| {
        print("cannot clean content {s}\n", .{@errorName(err)});
        return utilities.CustomErrors.CannotParseFile;
    };
    defer init.gpa.free(cleaned);

    var len: usize = 0;
    for (content) |c| {
        if (c != '\r' and c != '\n') {
            cleaned[len] = c;
            len += 1;
        }
    }

    return try miniumRequired(init, cleaned[0..len]);
}
