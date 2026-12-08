# Zig reference for Advent of Code

These examples target this project's Zig 0.17.1 and its `zig_regex` dependency.
Standard library APIs can change between Zig versions.

## Contents

- [Const, var, and cleanup](#const-var-and-cleanup)
- [Fixed-size arrays](#fixed-size-arrays)
- [Allocated arrays and slices](#allocated-arrays-and-slices)
- [Growable lists](#growable-lists)
  - [List of allocated strings](#list-of-allocated-strings)
  - [List of lists](#list-of-lists)
- [Strings](#strings)
  - [Splitting and tokenizing](#splitting-and-tokenizing)
  - [Reading and parsing file content](#reading-and-parsing-file-content)
  - [Formatting and printing](#formatting-and-printing)
- [Dictionaries / hash maps](#dictionaries--hash-maps)
  - [Hash map of allocated values](#hash-map-of-allocated-values)
- [Hash sets](#hash-sets)
- [Regular expressions with zig_regex](#regular-expressions-with-zig_regex)
- [Breadth-first search (BFS)](#breadth-first-search-bfs)
- [Casting and parsing values](#casting-and-parsing-values)
- [Control flow: if, switch, for, and while](#control-flow-if-switch-for-and-while)
- [Integer division and remainder](#integer-division-and-remainder)
- [Bitwise operations](#bitwise-operations)
- [Structs](#structs)
- [Untagged unions](#untagged-unions)
- [Tagged unions and pattern matching](#tagged-unions-and-pattern-matching)

Each code block is an independent snippet to put inside a function returning
`!void`. Assume these declarations:

```zig
const std = @import("std");
const Regex = @import("regex").Regex;
```

In the project, obtain an allocator with `const allocator = init.gpa;` from
`std.process.Init`, or pass a `std.mem.Allocator` into a helper function.
Examples that allocate assume a variable named `allocator` is available.
`try` propagates errors; `defer` runs when the enclosing scope exits, including
on errors. `errdefer` runs only when that scope exits with an error.

## Const, var, and cleanup

Use `const` when the binding will not be reassigned, and `var` when it needs to
change. Zig reports a local `var` that is never mutated. `const` does not
necessarily mean that memory referenced by the value is read-only:

```zig
const limit: i32 = 10;
var count: i32 = 0;
count += 1;

const bytes = try allocator.alloc(u8, 3); // constant slice binding, mutable bytes
defer allocator.free(bytes);
bytes[0] = 'A';

const read_only: []const u8 = bytes; // cannot mutate through this slice
std.debug.assert(count < limit and read_only[0] == 'A');
```

Similarly, `const p: *T` is a constant pointer to mutable `T`, while `*const T`
does not allow modifying `T` through that pointer. A `const` binding is not
automatically a compile-time constant.

`defer` is about ownership, not whether a binding is `const` or `var`: free an
owned allocation exactly once, but never free borrowed memory. The slice above
is `const` and can still be freed. A list or map whose `deinit` method needs a
mutable pointer must be declared `var`:

```zig
var list: std.ArrayList(i32) = .empty;
defer list.deinit(allocator);
try list.append(allocator, 42);

var map = std.AutoHashMap(i32, i32).init(allocator);
defer map.deinit();
try map.put(1, list.items[0]);
std.debug.assert(map.get(1).? == 42);
```

Defers run at the end of their enclosing scope in reverse order, including on
errors. If a map borrows strings from a list of lines, register the lines'
cleanup first and the map's cleanup second, so the map is destroyed first.
When returning ownership to a caller, don't `defer` its cleanup before
returning; use `errdefer` for cleanup on failure and let the caller clean up
after a successful return.

## Fixed-size arrays

Arrays have a length and element type known at compile time. They own their
elements directly and do not require an allocator or `defer`.

```zig
var numbers = [_]i32{ 10, 20, 30 }; // length inferred
var zeroes: [5]i32 = @splat(0);             // five zeroes
var grid: [2][3]u8 = @splat(@splat('.'));   // two rows, three columns

numbers[1] = 42;
zeroes[0] = numbers[1];
grid[0][1] = '#';
std.debug.assert(numbers.len == 3 and zeroes[0] == 42 and grid[0][1] == '#');
```

Use `var values: [10]i32 = undefined;` only if you initialize each element
before reading it. A slice such as `numbers[0..2]` is a view, not a copy; it
must not outlive the array.

## Allocated arrays and slices

When the length is known only at runtime, allocate a slice and free it with the
same allocator. `alloc` leaves elements uninitialized.

```zig
const input = try allocator.dupe(u8, "12345");
defer allocator.free(input);

const values = try allocator.alloc(i32, input.len);
defer allocator.free(values);
@memset(values, 0);
values[2] = 42;
std.debug.assert(values.len == input.len and values[2] == 42);
```

For example, `input` could instead be a line read from a file, making its length
known only at runtime. Zig's `[N]T` arrays require `N` at compile time; an
allocated `[]T` slice supports a runtime length.

`[]i32` is a mutable slice; `[]const i32` is a read-only view. A slice may
borrow storage, so only free it if you own the allocation. Do not free an array
or a slice into the middle of one.

## Growable lists

`std.ArrayList(T)` grows as needed. Its `items` field is a slice of the current
elements. Mutating a list can invalidate pointers and slices into its storage.

```zig
var list: std.ArrayList(i32) = .empty;
defer list.deinit(allocator);

try list.append(allocator, 10);
try list.appendSlice(allocator, &.{ 20, 30 });
list.items[0] = 11;
const last = list.pop().?; // null if empty
const first = list.orderedRemove(0); // shifts remaining elements
std.debug.assert(last == 30 and first == 11 and list.items.len == 1);

list.clearRetainingCapacity(); // reuse the allocation
```

`list.deinit(allocator)` releases the list's backing storage, not allocations
owned by its elements. Free those separately if necessary.

### List of allocated strings

Each copied string has its own allocation. Free the strings before
deinitializing the list. The `errdefer` covers failure between allocation and
successful insertion; after insertion, the list's cleanup owns the string.

```zig
var words: std.ArrayList([]u8) = .empty;
defer {
    for (words.items) |word| allocator.free(word);
    words.deinit(allocator);
}

for ([_][]const u8{ "north", "south" }) |text| {
    const word = try allocator.dupe(u8, text);
    errdefer allocator.free(word);
    try words.append(allocator, word);
}
std.debug.assert(std.mem.eql(u8, words.items[0], "north"));
```

### List of lists

Deinitialize every inner list, then the outer list. Keep the `errdefer` in a
small scope so it no longer applies once ownership has been transferred.

```zig
var rows: std.ArrayList(std.ArrayList(i32)) = .empty;
defer {
    for (rows.items) |*row| row.deinit(allocator);
    rows.deinit(allocator);
}

{
    var row: std.ArrayList(i32) = .empty;
    errdefer row.deinit(allocator);
    try row.appendSlice(allocator, &.{ 1, 2, 3 });
    try rows.append(allocator, row); // rows now owns the inner list
}
std.debug.assert(rows.items[0].items[1] == 2);
```

## Strings

Strings are byte slices, typically `[]const u8`. Indexing and length count
bytes, not Unicode characters. String literals are borrowed and must not be
freed.

```zig
const text = "  12,34  ";
const trimmed = std.mem.trim(u8, text, " \r\n");
var parts = std.mem.splitScalar(u8, trimmed, ',');
const first = parts.next().?;
const second = parts.next().?;
const number = try std.fmt.parseInt(i32, first, 10);
std.debug.assert(number == 12 and std.mem.eql(u8, second, "34"));
```

`splitScalar` includes empty fields. Use `std.mem.tokenizeScalar` when empty
fields should be skipped. The returned pieces borrow the original string.

To make a mutable copy or format a new string, own and free the result:

```zig
const copy = try allocator.dupe(u8, "hello");
defer allocator.free(copy);
copy[0] = 'H';

const message = try std.fmt.allocPrint(allocator, "{s} {d}", .{ copy, 42 });
defer allocator.free(message);
std.debug.assert(std.mem.eql(u8, message, "Hello 42"));
```

### Splitting and tokenizing

`splitSequence` uses the entire delimiter, while `splitScalar` uses one byte.
Both preserve empty fields, including a trailing empty field:

```zig
var parts = std.mem.splitSequence(u8, "Seed: abcde", ": ");
const label = parts.next() orelse return error.InvalidInput;
const seed = parts.next() orelse return error.InvalidInput;
std.debug.assert(std.mem.eql(u8, label, "Seed"));
std.debug.assert(std.mem.eql(u8, seed, "abcde"));
std.debug.assert(parts.next() == null);

var fields = std.mem.splitSequence(u8, "a::::b::", "::");
std.debug.assert(std.mem.eql(u8, fields.next().?, "a"));
std.debug.assert(std.mem.eql(u8, fields.next().?, ""));
std.debug.assert(std.mem.eql(u8, fields.next().?, "b"));
std.debug.assert(std.mem.eql(u8, fields.next().?, ""));
std.debug.assert(fields.next() == null);
```

Call `next()` once per field: for `"Seed: abcde"`, the first result is
`"Seed"`, not `"abcde"`. Use `orelse return error.InvalidInput` for required
fields rather than `.?`, which traps if the field is missing.

`tokenizeScalar` skips empty fields; `tokenizeSequence` does the same with a
multi-byte delimiter. `tokenizeAny(u8, text, ",; ")` instead treats **each**
byte in the delimiter string as a separator:

```zig
var tokens = std.mem.tokenizeAny(u8, "red, green;;blue", ",; ");
std.debug.assert(std.mem.eql(u8, tokens.next().?, "red"));
std.debug.assert(std.mem.eql(u8, tokens.next().?, "green"));
std.debug.assert(std.mem.eql(u8, tokens.next().?, "blue"));
std.debug.assert(tokens.next() == null);
```

These iterators and `std.mem.trim` return borrowed slices: they do not allocate
or copy the input. Keep the input alive while using the slices, and never free
them separately. Use `allocator.dupe(u8, slice)` if an independent owned copy
is needed, and free that copy when finished.

### Reading and parsing file content

`@embedFile` embeds the file at **compile time**, relative to the Zig source
file containing the call. For example, from `src/day08/day08.zig`:

```zig
const content = @embedFile("test_input_08.txt");
var lines = std.mem.tokenizeScalar(u8, content, '\n');
const seed_line = std.mem.trimEnd(u8, lines.next() orelse return error.InvalidInput, "\r");
const start_line = std.mem.trimEnd(u8, lines.next() orelse return error.InvalidInput, "\r");
const length_line = std.mem.trimEnd(u8, lines.next() orelse return error.InvalidInput, "\r");

var seed_parts = std.mem.splitSequence(u8, seed_line, ": ");
const seed_label = seed_parts.next() orelse return error.InvalidInput;
const seed = seed_parts.next() orelse return error.InvalidInput;
var start_parts = std.mem.splitSequence(u8, start_line, ": ");
const start_label = start_parts.next() orelse return error.InvalidInput;
const start_text = start_parts.next() orelse return error.InvalidInput;
var length_parts = std.mem.splitSequence(u8, length_line, ": ");
const length_label = length_parts.next() orelse return error.InvalidInput;
const length_text = length_parts.next() orelse return error.InvalidInput;
if (!std.mem.eql(u8, seed_label, "Seed") or
    !std.mem.eql(u8, start_label, "Password start") or
    !std.mem.eql(u8, length_label, "Password length"))
    return error.InvalidInput;

const start = try std.fmt.parseInt(i64, start_text, 10);
const length = try std.fmt.parseInt(usize, length_text, 10);
std.debug.assert(std.mem.eql(u8, seed, "abcde") and start == 60 and length == 8);
```

The embedded data is read-only and requires no `free`. Rebuild to incorporate
file changes. The tokenizer skips empty lines; `trimEnd` handles Windows CRLF.
For runtime input instead, the project's `utilities.readFileAsLines(init, path)`
returns owned lines; free each line and deinitialize the list after using all
borrowed fields, as shown below. This snippet assumes `init` and the project's
`utilities` import are available in `src/day08/day08.zig`:

```zig
var lines = try utilities.readFileAsLines(init, "src/day08/test_input_08.txt");
defer {
    for (lines.items) |line| init.gpa.free(line);
    lines.deinit(init.gpa);
}
if (lines.items.len < 3) return error.InvalidInput;
var parts = std.mem.splitSequence(u8, lines.items[0], ": ");
_ = parts.next(); // skip the label
const seed = parts.next() orelse return error.InvalidInput;
std.debug.assert(std.mem.eql(u8, seed, "abcde"));
```

The runtime path is relative to the process's working directory, not the source
file. Do not return or free `seed` separately: it borrows the first line.

### Formatting and printing

Zig uses a format string and a tuple of arguments, rather than interpolating
variable names directly into a string. The format string must be known at
compile time. Use `{s}` for a string, `{d}` for a decimal number, `{c}` for a
character, and `{{` or `}}` for literal braces.

Print a message to standard error without allocating a string:

```zig
const name = "SHOVEL";
const x: i32 = 12;
const y: i32 = -3;
std.debug.print("{s} is at {d},{d}\n", .{ name, x, y });
```

To keep the formatted result, allocate it and free it when finished:

```zig
const name = "SHOVEL";
const x: i32 = 12;
const y: i32 = -3;
const message = try std.fmt.allocPrint(allocator, "{s} is at {d},{d}", .{ name, x, y });
defer allocator.free(message);
std.debug.assert(std.mem.eql(u8, message, "SHOVEL is at 12,-3"));
```

For a bounded result, format into a local buffer without an allocator:

```zig
var buffer: [64]u8 = undefined;
const message = try std.fmt.bufPrint(&buffer, "score: {d}", .{42});
std.debug.print("{s}\n", .{message});
```

`bufPrint` returns a slice borrowing the buffer, so do not free it or use it
after the buffer goes out of scope. It returns an error if the buffer is too
small.

To print to standard output instead, use the project's `std.process.Init` and
flush the writer:

```zig
var buffer: [1024]u8 = undefined;
var output: std.Io.File.Writer = .init(.stdout(), init.io, &buffer);
try output.interface.print("Answer: {d}\n", .{42});
try output.interface.flush();
```

This last snippet assumes `init: std.process.Init` is available, as in the
project's `main` function.

## Dictionaries / hash maps

Use `AutoHashMap` for integer and other supported non-slice keys. `get` returns
an optional value; `getOrPut` inserts a key if absent. Iteration order is not
guaranteed.

```zig
var counts = std.AutoHashMap(i32, usize).init(allocator);
defer counts.deinit();

for ([_]i32{ 2, 3, 2 }) |number| {
    const entry = try counts.getOrPut(number);
    if (!entry.found_existing) entry.value_ptr.* = 0;
    entry.value_ptr.* += 1;
}

const count = counts.get(2) orelse 0;
std.debug.assert(count == 2 and counts.contains(3));
_ = counts.remove(3);

var it = counts.iterator();
while (it.next()) |entry| {
    std.debug.print("{d}: {d}\n", .{ entry.key_ptr.*, entry.value_ptr.* });
}
```

For string keys use `std.StringHashMap`; it compares string contents, but does
not copy or free the keys. Their storage must stay valid and unchanged while
they are in the map.

```zig
var scores = std.StringHashMap(i32).init(allocator);
defer scores.deinit();

try scores.put("elf", 42); // literal lives for the program's lifetime
std.debug.assert(scores.get("elf").? == 42);
```

The map frees its own storage, not allocations owned by keys or values. For
example, a map of adjacency lists needs to deinitialize each list first:

```zig
var graph = std.AutoHashMap(i32, std.ArrayList(i32)).init(allocator);
defer {
    var it = graph.valueIterator();
    while (it.next()) |list| list.deinit(allocator);
    graph.deinit();
}

const entry = try graph.getOrPut(1);
if (!entry.found_existing) entry.value_ptr.* = .empty;
try entry.value_ptr.append(allocator, 2);
```

Do not retain a map entry pointer across an operation that can grow or modify
the map.

### Hash map of allocated values

The map below owns its allocated string values. Deinitializing the map alone
would not free them:

```zig
var labels = std.AutoHashMap(i32, []u8).init(allocator);
defer {
    var it = labels.valueIterator();
    while (it.next()) |value| allocator.free(value.*);
    labels.deinit();
}

for ([_]i32{ 1, 2 }) |id| {
    const label = try std.fmt.allocPrint(allocator, "node-{d}", .{id});
    errdefer allocator.free(label);
    try labels.putNoClobber(id, label); // labels now owns the allocation
}
std.debug.assert(std.mem.eql(u8, labels.get(1).?, "node-1"));
```

`putNoClobber` requires a new key. If replacing or removing an owned value,
free the old value separately; otherwise it becomes unreachable and leaks.
Likewise, if a string-keyed map owns its keys, free those keys before
deinitializing the map, and handle replaced or removed keys explicitly.

## Hash sets

Zig can represent a set as a map whose value type is `void`:

```zig
var seen = std.AutoHashMap(i32, void).init(allocator);
defer seen.deinit();

try seen.put(42, {});
const entry = try seen.getOrPut(7);
std.debug.assert(!entry.found_existing and seen.contains(42));
_ = seen.remove(42);
```

Use `std.StringHashMap(void)` for string sets, with the same key-lifetime
requirements as string maps.

## Regular expressions with zig_regex

This project imports the package as `regex` in `build.zig`. Compile a pattern
once and deinitialize it when done. `findAll` returns an allocated array of
matches; deinitialize each match before freeing the array. Match slices borrow
the input, so keep the input alive while using them.

```zig
var regex = try Regex.compile(allocator, "-?\\d+");
defer regex.deinit();

const matches = try regex.findAll(allocator, "x=-12, y=34");
defer {
    for (matches) |*match| match.deinit(allocator);
    allocator.free(matches);
}

var total: i32 = 0;
for (matches) |match| {
    total += try std.fmt.parseInt(i32, match.slice, 10);
}
std.debug.assert(total == 22);
```

The doubled backslash is Zig string escaping: `"\\d+"` passes `\d+` to the
regex engine. For one match, `regex.find(input)` returns an optional match;
deinitialize a returned match as well.

## Breadth-first search (BFS)

For an unweighted graph, BFS finds shortest distances in number of edges. Mark
nodes visited **when enqueued**, so cycles do not enqueue them repeatedly.
This example uses contiguous node IDs as array indices:

```zig
const graph = [_][]const usize{
    &.{ 1, 2 }, // neighbors of 0
    &.{3},
    &.{3},
    &.{},
};
const Node = struct { id: usize, distance: usize };

var visited: [graph.len]bool = @splat(false);
var queue: std.ArrayList(Node) = .empty;
defer queue.deinit(allocator);

visited[0] = true;
try queue.append(allocator, .{ .id = 0, .distance = 0 });
var front: usize = 0;
var distance_to_3: ?usize = null;
while (front < queue.items.len) {
    const current = queue.items[front];
    front += 1;
    if (current.id == 3) {
        distance_to_3 = current.distance;
        break;
    }
    for (graph[current.id]) |neighbor| {
        if (!visited[neighbor]) {
            visited[neighbor] = true;
            try queue.append(allocator, .{
                .id = neighbor,
                .distance = current.distance + 1,
            });
        }
    }
}
std.debug.assert(distance_to_3.? == 2);
```

The front index advances instead of removing items, so dequeuing is constant
time. The list retains processed entries until cleared or deinitialized. For
non-contiguous IDs, use a hash set or map IDs to indices. For repeated searches,
reuse the queue and visited storage, resetting them before each search.

## Casting and parsing values

Zig requires explicit numeric conversions. The destination type is usually
inferred from the assignment or supplied with `@as`.

```zig
const signed: i32 = 42;
const index: usize = @intCast(signed); // integer to integer
const wide = @as(i64, signed);        // widening coercion
const floating: f64 = @floatFromInt(signed);
const integer: i32 = @intFromFloat(floating);
const smaller: f32 = @floatCast(floating);
const parsed = try std.fmt.parseInt(i32, "-42", 10);
std.debug.assert(index == 42 and wide == 42 and integer == 42 and
    smaller == 42 and parsed == -42);
```

`@intCast` requires the value to fit in the destination (a negative number
cannot become `usize`). `@intFromFloat` truncates toward zero and requires a
representable result. These casts have safety checks in safe builds; validate
untrusted input before casting, especially in `ReleaseFast`. `parseInt` returns
an error for invalid or out-of-range text.

For mixed integer types, convert an operand **before** arithmetic. `@as`
supplies the destination type to `@intCast`; it does not parse a string:

```zig
const start: i64 = 60;
const i: usize = 2;
if (i > std.math.maxInt(i64)) return error.IndexTooLarge;
const position = start - 1 + @as(i64, @intCast(i));
std.debug.assert(position == 61);
```

`@intCast(start - 1 + i)` does not work: the addition must type-check before
the result can be cast. For a signed value used as an index, check that it is
non-negative and representable as `usize` before `@intCast`; also check the
result against the slice length before indexing. Arithmetic itself can
overflow, so validate bounds or use `std.math.add` when inputs are untrusted.

## Control flow: if, switch, for, and while

`if` can execute a block or produce a value:

```zig
const temperature: i32 = -2;
const description = if (temperature < 0) "cold" else "warm";
if (temperature < 0) {
    std.debug.print("Below zero: {d}\n", .{temperature});
}
std.debug.assert(std.mem.eql(u8, description, "cold"));
```

`switch` can execute code blocks, or return a value. Include `else` when not
all values are listed; enumerations and tagged unions can instead list all
their variants.

```zig
const direction: u8 = 'N';
var x: i32 = 0;
var y: i32 = 0;
switch (direction) {
    'N' => {
        y += 1;
        std.debug.print("Moving north\n", .{});
    },
    'E' => x += 1,
    else => return error.InvalidDirection,
}

const axis = switch (direction) {
    'N', 'S' => "vertical",
    'E', 'W' => "horizontal",
    else => return error.InvalidDirection,
};
const score = switch (direction) {
    'N' => blk: {
        const distance = y + 2;
        break :blk distance * 10; // value of this branch
    },
    else => 0,
};
std.debug.assert(x == 0 and y == 1 and score == 30);
std.debug.assert(std.mem.eql(u8, axis, "vertical"));
```

A block in a value-producing branch uses a label and `break :label value`.
For tagged-union payloads, see [Tagged unions and pattern matching](#tagged-unions-and-pattern-matching).

Use `for` for arrays, slices, or ranges; capture an index with a second
iterable. Use `while` for a condition or an optional iterator:

```zig
const values = [_]i32{ 10, 20, 30 };
var total: i32 = 0;
for (values, 0..) |value, index| {
    if (index == 1) continue;
    total += value;
}

var count: usize = 0;
while (count < 3) : (count += 1) {
    if (count == 2) break;
}

var words = std.mem.tokenizeScalar(u8, "one two", ' ');
var word_count: usize = 0;
while (words.next()) |word| {
    std.debug.print("{s}\n", .{word});
    word_count += 1;
}
std.debug.assert(total == 40 and count == 2 and word_count == 2);
```

For a defined range, the start is inclusive and the end is exclusive:

```zig
var sum: usize = 0;
for (1..10) |n| {
    sum += n; // visits 1 through 9
}
std.debug.assert(sum == 45);

for (1..11) |n| {
    std.debug.print("{d}\n", .{n}); // visits 1 through 10
}
```

Range values are `usize`. Check for overflow before adding one to a
runtime upper bound to make it inclusive.

`break` exits the loop; `continue` skips to its next iteration. The `while`
continuation expression runs after a normal iteration or `continue`, not after
`break`.

## Integer division and remainder

For signed integer division Zig makes you choose the rounding rule when the
operands are not compile-time-known positive values:

```zig
const numerator: i32 = -5;
const denominator: i32 = 3;
const truncated = @divTrunc(numerator, denominator); // -1, toward zero
const floored = @divFloor(numerator, denominator);   // -2, toward negative infinity
const remainder = @rem(numerator, denominator);      // -2, pairs with @divTrunc
const modulo = @mod(numerator, denominator);         // 1, pairs with @divFloor
const exact = @divExact(@as(i32, 12), 3);            // 4
std.debug.assert(truncated == -1 and floored == -2 and
    remainder == -2 and modulo == 1 and exact == 4);
```

`@divExact` requires an evenly divisible result; it is not rounding division.
For example, `@divExact(5, 2)` violates that requirement. Division or remainder
by zero, signed division overflow, and an inexact `@divExact` are invalid;
safe builds check these conditions. Validate inputs rather than relying on
checks in `ReleaseFast`. For unsigned integers, `/` and `%` are also available.

## Bitwise operations

Use integer bitwise operators `&` (AND), `|` (OR), `^` (XOR), `~` (NOT),
`<<` (left shift), and `>>` (right shift). These are different from Boolean
`and`, `or`, and `!`.

```zig
const a: u8 = 0b1100;
const b: u8 = 0b1010;
std.debug.assert((a & b) == 0b1000);
std.debug.assert((a | b) == 0b1110);
std.debug.assert((a ^ b) == 0b0110);
std.debug.assert(~a == 0b11110011);
std.debug.assert((a << 1) == 0b00011000);
std.debug.assert((a >> 1) == 0b00000110);
```

An integer can also hold a set of flags:

```zig
var flags: u8 = 0;
const mask: u8 = 1 << 2;
flags |= mask;                    // set bit 2
const is_set = (flags & mask) != 0;
flags &= ~mask;                   // clear bit 2
flags ^= mask;                    // toggle bit 2
std.debug.assert(is_set and flags == mask);
```

Use a fixed-width unsigned type for predictable masks. For a runtime shift,
the shift amount must have an appropriate integer type and be smaller than the
bit width; for example, use `u3` for shifting a `u8` by 0 through 7. Check an
external index before converting it. Bits shifted out are discarded.

## Structs

A struct groups fields and can define methods. The first parameter of a method
is conventionally called `self`; use a pointer when the method must change the
original value.

```zig
const Point = struct {
    x: i32,
    y: i32 = 0, // default value

    fn moveRight(self: *@This(), amount: i32) void {
        self.x += amount;
    }

    fn sum(self: @This()) i32 {
        return self.x + self.y;
    }
};

var point = Point{ .x = 2, .y = 3 };
point.moveRight(4);
const other: Point = .{ .x = 1 }; // y uses its default
std.debug.assert(point.sum() == 9 and other.y == 0);
```

The struct itself does not need an allocator or `defer`. If a field owns an
allocation, define a `deinit` method for that field and call it when the owner
is finished, as with the nested containers above.

## Untagged unions

A `union` stores one of several different field types in shared storage. An
untagged union does not expose a tag you can switch on; you must know which
field is active yourself. Accessing an inactive field is invalid.

```zig
const Value = union {
    number: i32,
    text: []const u8,
};

var value = Value{ .number = 42 };
std.debug.assert(value.number == 42);
value = .{ .text = "hello" };
std.debug.assert(std.mem.eql(u8, value.text, "hello"));
```

The string here is a borrowed literal. If an active field owns memory, clean it
up before replacing the union or ending its lifetime.

## Tagged unions and pattern matching

`union(enum)` stores a tag identifying the active field. As in Day 5, each
variant can contain a struct with an `execute` method:

```zig
const AddButton = struct {
    value: i32,
    fn execute(self: @This(), state: i32) i32 {
        return state + self.value;
    }
};
const MulButton = struct {
    value: i32,
    fn execute(self: @This(), state: i32) i32 {
        return state * self.value;
    }
};
const Button = union(enum) {
    add: AddButton,
    multiply: MulButton,
};

const button = Button{ .multiply = .{ .value = 3 } };
const result = switch (button) {
    .add => |b| b.execute(4),
    .multiply => |b| b.execute(4),
};
std.debug.assert(result == 12);
```

`switch` selects the active variant and `|b|` captures its payload. The
compiler checks that all variants are handled.

To perform multiple statements without returning a value, use a block for each
branch and omit the assignment:

```zig
const Point = union(enum) {
    basic: struct { id: []const u8, x: i32, y: i32 },
    reference: struct { id: []const u8, ref: []const u8 },
    between: struct { id: []const u8, left: []const u8, right: []const u8 },
};
const current = Point{ .basic = .{ .id = "A", .x = 2, .y = 3 } };
var handled = false;

switch (current) {
    .basic => |b| {
        std.debug.print("{s}: {d},{d}\n", .{ b.id, b.x, b.y });
        handled = true;
    },
    .reference => |r| {
        std.debug.print("{s} references {s}\n", .{ r.id, r.ref });
        handled = true;
    },
    .between => |b| {
        std.debug.print("{s} is between {s} and {s}\n", .{ b.id, b.left, b.right });
        handled = true;
    },
}
std.debug.assert(handled);
```

When every payload supports the same operation, Day 5 uses `inline else` to
avoid repeating the call:

```zig
const AddButton = struct {
    value: i32,
    fn execute(self: @This(), state: i32) i32 {
        return state + self.value;
    }
};
const MulButton = struct {
    value: i32,
    fn execute(self: @This(), state: i32) i32 {
        return state * self.value;
    }
};
const Button = union(enum) { add: AddButton, multiply: MulButton };
const buttons = [_]Button{
    .{ .add = .{ .value = 2 } },
    .{ .multiply = .{ .value = 3 } },
};

var state: i32 = 1;
for (buttons) |button| {
    state = switch (button) {
        inline else => |b| b.execute(state),
    };
}
std.debug.assert(state == 9);
```

`inline else` generates a branch for each remaining tag, so `b` has the
appropriate concrete payload type in each branch. Every covered payload must
support the call and produce a compatible result. For owned payloads, switch on
the active tag during cleanup and deinitialize that payload if needed.
