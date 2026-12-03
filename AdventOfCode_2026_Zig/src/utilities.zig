const std = @import("std");

pub fn readFileAsLines(init: std.process.Init, path: []const u8) !std.ArrayList([]const u8) {
    const io = init.io;
    const cwd = std.Io.Dir.cwd();
    const allocator = init.gpa;

    var file = try cwd.openFile(io, path, .{ .mode = .read_only });
    defer file.close(io);
    var buf: [4096]u8 = undefined;
    var reader = file.readerStreaming(io, &buf);
    var r = &reader.interface;

    var lines: std.ArrayList([]const u8) = .empty;
    errdefer {
        for (lines.items) |line| allocator.free(line);
        lines.deinit(allocator);
    }

    while (try r.takeDelimiter('\n')) |raw_line| {
        const line = std.mem.trimEnd(u8, raw_line, "\r");
        const copy = try allocator.dupe(u8, line);
        errdefer allocator.free(copy);
        try lines.append(allocator, copy);
    }
    return lines;
}
