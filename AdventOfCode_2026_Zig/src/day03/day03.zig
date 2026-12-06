const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day03/test_input_03.txt";
const path = "src/day03/day03.txt";

const Coord = struct { row: i32, col: i32 };

fn contains(trees: std.ArrayList(Coord), target: Coord) bool {
    for (trees.items) |tree| {
        if (tree.row == target.row and tree.col == target.col)
            return true;
    }
    return false;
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

    var result: i32 = 0;
    const maxRow = lines.items.len;
    const maxCol = lines.items[0].len;
    for (lines.items, 0..) |line, row| {
        for (line, 0..) |char, col| {
            if (char == '#') {
                for (1..(maxRow - row)) |d| {
                    if (row + d < maxRow and col + d < maxCol and
                        lines.items[row][col + d] == '#' and
                        lines.items[row + d][col + d] == '#' and
                        lines.items[row + d][col] == '#')
                    {
                        result += 1;
                    }
                }
            }
        }
    }

    return result;
}

pub fn part2(init: std.process.Init) !i32 {
    var lines = try parseContent(init);
    defer {
        for (lines.items) |line| init.gpa.free(line);
        lines.deinit(init.gpa);
    }

    var result: i32 = 0;

    var trees: std.ArrayList(Coord) = .empty;
    defer trees.deinit(init.gpa);

    var treemap = std.AutoHashMap(Coord, void).init(init.gpa);
    defer treemap.deinit();

    for (lines.items, 0..) |line, row| {
        for (line, 0..) |char, col| {
            if (char == '#') {
                trees.append(init.gpa, Coord{ .row = @intCast(row), .col = @intCast(col) }) catch {};
                treemap.put(Coord{ .row = @intCast(row), .col = @intCast(col) }, {}) catch |err| {
                    std.debug.print("Error inserting into treemap: {s}\n", .{@errorName(err)});
                    return utilities.CustomErrors.CannotInsertIntoTreemap;
                };
            }
        }
    }

    for (0..trees.items.len - 1) |i| {
        const tree1 = trees.items[i];
        for (i..trees.items.len - 1) |j| {
            const tree2 = trees.items[j];
            const dr = tree2.row - tree1.row;
            const dc = tree2.col - tree1.col;
            if (dc > 0) {
                const tree3 = Coord{ .row = tree1.row + dc, .col = tree1.col - dr };
                const tree4 = Coord{ .row = tree2.row + dc, .col = tree2.col - dr };

                if (treemap.contains(tree1) and
                    treemap.contains(tree2) and
                    treemap.contains(tree3) and
                    treemap.contains(tree4))
                {
                    result += 1;
                }
            }
        }
    }

    return result;
}
