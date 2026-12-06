const std = @import("std");
const utilities = @import("../utilities.zig");

const print = std.debug.print;

// const path = "src/day05/test_input_05.txt";
const path = "src/day05/day05.txt";

const SimpleButton = struct {
    value: i32,
    pub fn execute(self: SimpleButton, state: i32) i32 {
        if (state == 0) return self.value;
        return state * 10 + self.value;
    }
};

const MulButton = struct {
    value: i32,
    pub fn execute(self: MulButton, state: i32) i32 {
        return state * self.value;
    }
};

const DivButton = struct {
    value: i32,
    pub fn execute(self: DivButton, state: i32) i32 {
        return @divTrunc(state, self.value);
    }
};

const ReplaceButton = struct {
    val1: i32,
    val2: i32,
    pub fn execute(self: ReplaceButton, state: i32) i32 {
        if (state == 0) {
            if (self.val1 == 0) return self.val2;
            return 0;
        }
        var i: i32 = 0;
        var replaced: i32 = 0;
        var tmp = state;
        while (tmp > 0) {
            var digit = @rem(tmp, 10);
            tmp = @divTrunc(tmp, 10);
            if (digit == self.val1)
                digit = self.val2;
            replaced = replaced + digit * std.math.pow(i32, 10, i);
            i += 1;
        }

        return replaced;
    }
};

const OctButton = struct {
    pub fn execute(_: OctButton, state: i32) i32 {
        var i: i32 = 0;
        var octal: i32 = 0;
        var tmp = state;
        while (tmp > 0) {
            const digit = @rem(tmp, 8);
            tmp = @divTrunc(tmp, 8);
            octal = octal + digit * std.math.pow(i32, 10, i);
            i += 1;
        }

        return octal;
    }
};

const BkspButton = struct {
    pub fn execute(_: BkspButton, state: i32) i32 {
        return @divTrunc(state, 10);
    }
};

const Button = union(enum) {
    simpleButton: SimpleButton,
    mulButton: MulButton,
    divButton: DivButton,
    replaceButton: ReplaceButton,
    octalButton: OctButton,
    bkspButton: BkspButton,
};

fn parseContent(init: std.process.Init) ![]const u8 {
    const line = utilities.readFileAsLine(init, path) catch |err| {
        print("cannot parse file {s} - {s}\n", .{ path, @errorName(err) });
        return utilities.CustomErrors.CannotParseFile;
    };
    return line;
}

fn explore(allocator: std.mem.Allocator, buttons: []const Button, maxDepth: ?usize, limit: i32) i32 {
    var seen = std.AutoHashMap(i32, void).init(allocator);
    defer seen.deinit();
    var frontier: std.ArrayList(i32) = .empty;
    defer frontier.deinit(allocator);
    frontier.append(allocator, 0) catch unreachable;
    seen.put(0, {}) catch unreachable;

    var depth: usize = 0;
    while (frontier.items.len > 0 and (maxDepth == null or depth < maxDepth.?)) : (depth += 1) {
        var next: std.ArrayList(i32) = .empty;
        for (buttons) |button| {
            for (frontier.items) |state| {
                const v = switch (button) {
                    inline else => |b| b.execute(state),
                };
                if (v > limit) continue;
                const entry = seen.getOrPut(v) catch unreachable;
                if (!entry.found_existing) next.append(allocator, v) catch unreachable;
            }
        }
        frontier.deinit(allocator);
        frontier = next;
    }

    var sum: i32 = 0;
    var it = seen.keyIterator();
    while (it.next()) |k| sum += k.*;
    return sum;
}

pub fn part1(init: std.process.Init) !i32 {
    const allocator = init.gpa;
    const line = try parseContent(init);
    defer allocator.free(line);

    var buttons = std.mem.splitScalar(u8, line, ' ');
    var listBuffer: [16]Button = undefined;
    var microwave = std.ArrayList(Button).initBuffer(&listBuffer);
    // defer microwave.deinit(allocator);

    // autofix
    while (buttons.next()) |button| {
        if (std.mem.indexOf(u8, button, "bksp") != null) {
            const b = Button{ .bkspButton = BkspButton{} };
            microwave.appendAssumeCapacity(b);
        } else if (std.mem.indexOf(u8, button, "oct") != null) {
            const b = Button{ .octalButton = OctButton{} };
            microwave.appendAssumeCapacity(b);
        } else if (button[1] == '*') {
            const b = Button{ .mulButton = MulButton{ .value = @intCast(button[2] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else if (button[1] == '/') {
            const b = Button{ .divButton = DivButton{ .value = @intCast(button[2] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else if (button[2] == '-') {
            const b = Button{ .replaceButton = ReplaceButton{ .val1 = @intCast(button[1] - '0'), .val2 = @intCast(button[4] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else {
            const b = Button{ .simpleButton = SimpleButton{ .value = @intCast(button[1] - '0') } };
            microwave.appendAssumeCapacity(b);
        }
    }

    return explore(allocator, microwave.items, 3, std.math.maxInt(i32));
}

pub fn part2(init: std.process.Init) !i32 {
    const allocator = init.gpa;
    const line = try parseContent(init);
    defer allocator.free(line);

    var buttons = std.mem.splitScalar(u8, line, ' ');
    var listBuffer: [16]Button = undefined;
    var microwave = std.ArrayList(Button).initBuffer(&listBuffer);

    while (buttons.next()) |button| {
        if (std.mem.indexOf(u8, button, "bksp") != null) {
            const b = Button{ .bkspButton = BkspButton{} };
            microwave.appendAssumeCapacity(b);
        } else if (std.mem.indexOf(u8, button, "oct") != null) {
            const b = Button{ .octalButton = OctButton{} };
            microwave.appendAssumeCapacity(b);
        } else if (button[1] == '*') {
            const b = Button{ .mulButton = MulButton{ .value = @intCast(button[2] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else if (button[1] == '/') {
            const b = Button{ .divButton = DivButton{ .value = @intCast(button[2] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else if (button[2] == '-') {
            const b = Button{ .replaceButton = ReplaceButton{ .val1 = @intCast(button[1] - '0'), .val2 = @intCast(button[4] - '0') } };
            microwave.appendAssumeCapacity(b);
        } else {
            const b = Button{ .simpleButton = SimpleButton{ .value = @intCast(button[1] - '0') } };
            microwave.appendAssumeCapacity(b);
        }
    }

    return explore(allocator, microwave.items, null, 9999);
}
