const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day01/test_input_01.txt";
const path = "src/day01/day01.txt";

const Entry = struct { key: i32, count: i32 };

fn ascSort(_: void, a: Entry, b: Entry) bool {
    return a.count < b.count;
}

fn desSort(_: void, a: Entry, b: Entry) bool {
    return a.count > b.count;
}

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

    var map = std.AutoHashMap(i32, i32).init(init.gpa);
    defer map.deinit();

    for (lines.items) |line| {
        const v = std.fmt.parseInt(i32, line, 10) catch |err| {
            print("cannot parse line {s} - {s}\n", .{ line, @errorName(err) });
            return utilities.CustomErrors.CannotParseFile;
        };
        const entry = map.getOrPutValue(v, 0) catch unreachable;
        entry.value_ptr.* += 1;
    }

    var entries: std.ArrayList(Entry) = .empty;
    defer entries.deinit(init.gpa);

    var iterator = map.iterator();
    while (iterator.next()) |item| {
        entries.append(init.gpa, .{ .key = item.key_ptr.*, .count = item.value_ptr.* }) catch |err| {
            print("cannot build sort list: {s}\n", .{@errorName(err)});
            return utilities.CustomErrors.CannotBuildSortList;
        };
    }
    std.sort.pdq(Entry, entries.items, {}, desSort);

    var result: i32 = 1;
    for (entries.items[0..3]) |entry| {
        result *= entry.key;
    }

    return result;
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var map = std.AutoHashMap(i32, i32).init(init.gpa);
    defer map.deinit();

    for (lines.items) |line| {
        const v = std.fmt.parseInt(i32, line, 10) catch |err| {
            print("cannot parse line {s} - {s}\n", .{ line, @errorName(err) });
            return utilities.CustomErrors.CannotParseFile;
        };
        const entry = map.getOrPutValue(v, 0) catch unreachable;
        entry.value_ptr.* += 1;
    }

    var entries: std.ArrayList(Entry) = .empty;
    defer entries.deinit(init.gpa);

    var iterator = map.iterator();
    while (iterator.next()) |item| {
        entries.append(init.gpa, .{ .key = item.key_ptr.*, .count = item.value_ptr.* }) catch |err| {
            print("cannot build sort list: {s}\n", .{@errorName(err)});
            return utilities.CustomErrors.CannotBuildSortList;
        };
    }
    std.sort.pdq(Entry, entries.items, {}, ascSort);

    var result: i32 = 1;
    for (entries.items[0..3]) |entry| {
        result *= entry.key;
    }

    return result;
}
