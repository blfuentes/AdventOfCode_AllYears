const std = @import("std");

const print = std.debug.print;
const format = std.mem.print;
const httpClient = std.http.Client.fetch;

const UtilitiesError = error{ FileNotFound, EmptyFile, AccessDenied, SessionNotAvailable, FileContentNotAvailable };

pub const CustomErrors = error{ CannotParseFile, CannotBuildSortList, CannotInsertIntoTreemap };

fn fetchContent(init: std.process.Init, session_key: []const u8, year: u32, day: u32) ![]const u8 {
    const allocator = init.gpa;

    var buffer: [64]u8 = undefined;
    const content_url = format(&buffer, "https://adventofcode.com/{d}/day/{d}/input", .{ year, day }) catch |e| {
        print("Fetch content: cannot format content url. {s}", .{@errorName(e)});
        return e;
    };
    var client: std.http.Client = .{ .io = init.io, .allocator = allocator };
    defer client.deinit();

    const key = std.mem.trimEnd(u8, session_key, "\r\n");
    const session_header = try std.fmt.allocPrint(allocator, "session={s}", .{key});
    defer allocator.free(session_header);
    const headers = [_]std.http.Header{
        .{ .name = "Cookie", .value = session_header },
    };

    var redirect_buffer: [8 * 1024]u8 = undefined;
    var body: std.Io.Writer.Allocating = .init(allocator);
    defer body.deinit();

    const result = client.fetch(.{ .location = .{ .url = content_url }, .method = .GET, .redirect_buffer = &redirect_buffer, .response_writer = &body.writer, .extra_headers = &headers, .payload = null }) catch |fetch_error| {
        print("Fetch content: cannot fetch input content. {s}\n", .{@errorName(fetch_error)});
        return fetch_error;
    };
    if (result.status != .ok) {
        print("Fetch content: server returned HTTP {d}.\n", .{@backingInt(result.status)});
        return UtilitiesError.FileContentNotAvailable;
    }
    return try body.toOwnedSlice();
}

pub fn assureContent(init: std.process.Init, year: u32, day: u32) void {
    const io = init.io;
    const cwd = std.Io.Dir.cwd();
    const allocator = init.gpa;

    // if I don't have session key, it doesn't matter,
    // I cannot assure content can be updated
    // check if session file exists to download the content
    const session_file = cwd.openFile(io, "src/session.txt", .{ .mode = .read_only }) catch |s_error| {
        print("Assure content: Session key skipped. {s}\n", .{@errorName(s_error)});
        return;
    };
    defer session_file.close(io);

    var session_buffer: [256]u8 = undefined;
    var session_reader = session_file.readerStreaming(init.io, &session_buffer);

    const session_key = session_reader.interface.allocRemaining(init.gpa, .unlimited) catch |s_reader_error| {
        print("Assure content: Cannot read session file. {s}\n", .{@errorName(s_reader_error)});
        return;
    };
    defer allocator.free(session_key);
    if (session_key.len == 0) {
        print("Assure content: Session key is empty.\n", .{});
        return;
    }

    // file content exists and is available
    var file_content_name_buffer: [32]u8 = undefined;
    const content_path = format(&file_content_name_buffer, "src/day{d:0>2}/day{d:0>2}.txt", .{ day, day }) catch |e| {
        print("Cannot format content path: {s}\n", .{@errorName(e)});
        return;
    };

    const needs_content = blk: {
        const existing_file = cwd.openFile(io, content_path, .{ .mode = .read_only }) catch |err| {
            if (err == error.FileNotFound) break :blk true;
            print("Assure content: cannot open file content {s}\n", .{@errorName(err)});
            return;
        };
        defer existing_file.close(io);

        var buffer: [4096]u8 = undefined;
        var reader = existing_file.readerStreaming(io, &buffer);
        const content = reader.interface.allocRemaining(allocator, .unlimited) catch |err| {
            print("Assure content: cannot read file content {s}\n", .{@errorName(err)});
            return;
        };
        defer allocator.free(content);
        break :blk content.len == 0;
    };

    if (needs_content) {
        // need to download content
        const fetched_content = fetchContent(init, session_key, year, day) catch |fetch_error| {
            print("Assure content: cannot download file content. {s}\n", .{@errorName(fetch_error)});
            return;
        };
        defer allocator.free(fetched_content);

        cwd.writeFile(io, .{ .sub_path = content_path, .data = fetched_content }) catch |err| {
            print("Assure content: cannot write file content {s}\n", .{@errorName(err)});
            return;
        };
    }
}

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

pub fn readFileAsLine(init: std.process.Init, path: []const u8) ![]u8 {
    const file = try std.Io.Dir.cwd().openFile(init.io, path, .{});
    defer file.close(init.io);

    var buffer: [4096]u8 = undefined;
    var reader = file.readerStreaming(init.io, &buffer);

    return reader.interface.allocRemaining(init.gpa, .unlimited) catch |err| switch (err) {
        error.ReadFailed => return reader.err.?,
        else => return err,
    };
}
