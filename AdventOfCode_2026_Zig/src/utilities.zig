const std = @import("std");
const print = std.debug.print;
const format = std.mem.print;

const UtilitiesError = error{ FileNotFound, EmptyFile, AccessDenied, SessionNotAvailable, FileContentNotAvailable };

fn fetchContent(init: std.process.Init, session_key: []const u8, year: u32, day: u32) ![]const u8 {
    _ = session_key; // autofix
    _ = year; // autofix
    const io = init.io;
    _ = io; // autofix
    const cwd = std.Io.Dir.cwd();
    _ = cwd; // autofix
    const allocator = init.gpa;
    _ = allocator; // autofix

    var buffer: [32]u8 = undefined;
    const content_url = try format(&buffer, "src/day{d:0>2}/day{d:0>2}.txt", .{ day, day });
    _ = content_url; // autofix

    return "";
}

fn readContent(init: std.process.Init, day: u32) ![]const u8 {
    const io = init.io;
    const cwd = std.Io.Dir.cwd();
    const allocator = init.gpa;

    var buffer: [32]u8 = undefined;
    const content_path = try format(&buffer, "src/day{d:0>2}/day{d:0>2}.txt", .{ day, day });

    const file_content = cwd.openFile(io, content_path, .{}) catch |fc_err| {
        print("cannot open content file {s}\n", .{@errorName(fc_err)});
        return UtilitiesError.AccessDenied;
    };

    defer file_content.close(io);

    var file_content_buffer: [4096]u8 = undefined;
    var reader = file_content.readerStreaming(init.io, &file_content_buffer);

    const content = reader.interface.allocRemaining(init.gpa, .unlimited) catch |content_reader_error| {
        return content_reader_error;
    };
    defer allocator.free(content);

    return content;
}

fn fetchSession(init: std.process.Init) ![]const u8 {
    const io = init.io;
    const cwd = std.Io.Dir.cwd();
    const allocator = init.gpa;

    // check if session file exists to download the content
    const session_file = cwd.openFile(io, "src/session.txt", .{ .mode = .read_only }) catch |s_error| {
        print("session file doesn't exist: {s}\n", .{@errorName(s_error)});
        return s_error;
    };
    defer session_file.close(io);

    var session_buffer: [256]u8 = undefined;
    var reader = session_file.readerStreaming(init.io, &session_buffer);

    const session_key = reader.interface.allocRemaining(init.gpa, .unlimited) catch |s_reader_error| {
        return s_reader_error;
    };
    defer allocator.free(session_key);
    if (session_key.len == 0) {
        print("Missing session key.\n", .{});
        return UtilitiesError.EmptyFile;
    }

    return session_key;
}

pub fn downloadContent(init: std.process.Init, year: u32, day: u32) !void {
    const io = init.io;
    const cwd = std.Io.Dir.cwd();
    const allocator = init.gpa;

    // file content exists and is available
    var buffer: [4096]u8 = undefined;
    const content_path = try format(&buffer, "src/day{d:0>2}/day{d:0>2}.txt", .{ day, day });
    const existing_file_content = cwd.openFile(io, content_path, .{ .mode = .read_only }) catch |err| {
        if (err == error.FileNotFound) {
            const created_file_content = cwd.createFile(io, content_path, .{}) catch |fc_err| {
                print("cannot create content file {s}\n", .{@errorName(fc_err)});
                return UtilitiesError.AccessDenied;
            };

            defer created_file_content.close(io);
        };
    };
    defer existing_file_content.close(io);

    return;

    var buffer: [32]u8 = undefined;

    // check if session is available
    var session_available = true;
    const session_key = fetchSession(init) catch |s_error| {
        print("Error: downloadContent-fetchSession {s}\n", .{@errorName(s_error)});
        session_available = false;
        return s_error;
    };
    defer allocator.free(session_key);
    print("Info: session_key: {s}\n", .{session_key});

    if (file_content_exists) {
        var file_content_buffer: [4096]u8 = undefined;
        var reader = existing_file_content.readerStreaming(init.io, &file_content_buffer);

        const file_content = reader.interface.allocRemaining(init.gpa, .unlimited) catch |content_reader_error| {
            return content_reader_error;
        };
        defer allocator.free(file_content);

        if (file_content.len == 0) {
            file_content_available = false;
        }
    } else {
        const created_file_content = cwd.createFile(io, content_path, .{}) catch |fc_err| {
            print("cannot create content file {s}\n", .{@errorName(fc_err)});
            return UtilitiesError.AccessDenied;
        };

        defer created_file_content.close(io);
        // file_content_exists = true;
    }

    if (!file_content_available) {
        if (!session_available) {
            print("Error: downloadContent: {s}\n", .{@errorName(UtilitiesError.SessionNotAvailable)});
            return UtilitiesError.SessionNotAvailable;
        } else {
            const file_content = fetchContent(init, session_key, year, day) catch |fetch_error| {
                print("Error: downloadContent-fetchContent: {s}\n", .{fetch_error});
                return;
            };
            defer allocator.free(file_content);

            print("Content: {s}\n", .{file_content});
        }
    } else {
        const file_content = readContent(init, day) catch |f_error| {
            print("Error: downloadContent-readContent: {s}\n", .{@errorName(f_error)});
            return UtilitiesError.FileContentNotAvailable;
        };
        defer allocator.free(file_content);

        print("Content: {s}\n", .{file_content});
    }

    return;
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
