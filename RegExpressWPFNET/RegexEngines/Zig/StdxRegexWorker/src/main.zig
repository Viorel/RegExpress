const std = @import("std");
const Io = std.Io;
const json = std.json;

//const StdxRegexWorker = @import("StdxRegexWorker");
const stdx = @import("stdx");

const OPTIONS_TYPE = struct {
    case_insensitive: bool = false,
    multi_line: bool = false,
    dot_matches_line_feed: bool = false,
    swap_greed: bool = false,
    //
    storageSize: ?usize = null,
};

const INPUT_TYPE = struct {
    pattern: []u8,
    text: []u8,
    options: OPTIONS_TYPE = .{},
};

const OUTPUT = struct {
    names: ?[]?[]const u8,
    matches: ?[][]i32,
};

pub fn main1(init: std.process.Init) !void {
    @setRuntimeSafety(true);

    const allocator = init.arena.allocator();
    const stdin = Io.File.stdin();
    const stdout = Io.File.stdout();
    //const stderr = Io.File.stderr();

    var stdin_buffer: [512]u8 = undefined;
    var stdin_reader_wrapper = stdin.readerStreaming(init.io, &stdin_buffer);
    const reader: *std.Io.Reader = &stdin_reader_wrapper.interface;

    var input_al: std.ArrayList(u8) = .empty;

    try reader.appendRemaining(allocator, &input_al, std.Io.Limit.unlimited);

    const input_string = input_al.items;

    //std.debug.print("input_string: '{s}'\n", .{input_string});

    const input_parsed_object = try json.parseFromSlice(INPUT_TYPE, allocator, input_string, .{});
    //defer input_parsed_object.deinit();

    const input_object = input_parsed_object.value;

    const pattern = input_object.pattern;
    const text = input_object.text;
    const options = input_object.options;

    var compile_options: stdx.regex.Options = .{};

    compile_options.flags.case_insensitive = options.case_insensitive;
    compile_options.flags.multi_line = options.multi_line;
    compile_options.flags.dot_matches_line_feed = options.dot_matches_line_feed;
    compile_options.flags.swap_greed = options.swap_greed;

    var storage_for_names: [stdx.regex.constants.group_names_max](stdx.regex.GroupName) = undefined;
    compile_options.names = &storage_for_names;

    const default_instructions_len = 1000; // the instructions a pattern of the regex example may take. See also: 'stdx.constants.instructions_max'
    var storage: std.ArrayList(stdx.regex.Instruction) = .empty;
    const storage_slice: []stdx.regex.Instruction = try storage.addManyAsSlice(allocator, options.storageSize orelse default_instructions_len);

    const features = stdx.platform.CpuFeatures.detect();
    const program = try stdx.regex.compile(pattern, compile_options, storage_slice);
    const cache_words = stdx.regex.constants.cache_words_default;
    const memory = try allocator.alloc(u64, stdx.regex.Searcher.memory_len(program.forward_len, program.slot_count(), cache_words));
    //defer allocator.free(memory);
    var searcher: stdx.regex.Searcher = undefined;
    searcher.init(&program, &.{ .features = features }, memory);

    var matches_arr: std.ArrayList([]i32) = .empty;

    var from: usize = 0;

    while (true) {
        const groups = searcher.captures(text, from) orelse break;

        var groups_arr: std.ArrayList(i32) = .empty;

        const group_0 = groups.get(0) orelse std.debug.panic("Main group is null", .{});

        try groups_arr.appendSlice(allocator, &.{ @intCast(group_0.start), @intCast(group_0.end) });

        for (1..program.group_count) |i| {
            const group = groups.get(i);

            if (group) |g| {
                try groups_arr.appendSlice(allocator, &.{ @intCast(g.start), @intCast(g.end) });
            } else {
                try groups_arr.appendSlice(allocator, &.{ -1, -1 });
            }
        }

        try matches_arr.append(allocator, groups_arr.items);

        if (group_0.start == group_0.end) {
            // empty match

            if (group_0.end >= text.len) break; // (otherwise "index out of bound")

            const len = try std.unicode.utf8ByteSequenceLength(text[group_0.end]);
            from = group_0.end + len;
        } else {
            from = group_0.end;
        }

        if (from >= text.len) break; // (otherwise "index out of bound")
    }

    //

    var names: std.ArrayList(?[]const u8) = .empty;

    for (program.names) |name| {
        // if not cloned, names are overwritten
        // TODO: clarify
        var name_clone: std.ArrayList(u8) = .empty;
        try name_clone.appendSlice(allocator, name.name());
        const group_index = name.group;

        //std.debug.print("NAME {s} {any}\n", .{ name_clone.items, group_index });

        // Note. 'names.resize' does not initialize elements to null
        if (group_index > names.items.len) {
            try names.appendNTimes(allocator, null, group_index - names.items.len);
        }

        names.items[group_index - 1] = name_clone.items;
    }

    //

    const output_object: OUTPUT = .{ .names = names.items, .matches = matches_arr.items };

    const json_options: std.json.Stringify.Options = .{ .whitespace = .minified, .escape_unicode = true };
    const output_json = try std.fmt.allocPrint(allocator, "{f}\n", .{std.json.fmt(output_object, json_options)});

    try stdout.writeStreamingAll(init.io, output_json);
}

var init_arg: ?std.process.Init = null;

pub fn main(init: std.process.Init) !void {
    init_arg = init;
    @setRuntimeSafety(true);

    const allocator = init.arena.allocator();
    const stderr = Io.File.stderr();

    main1(init) catch |err| {
        const error_text = try std.fmt.allocPrint(allocator, "{s}\n", .{@errorName(err)});
        try stderr.writeStreamingAll(init.io, error_text);
        std.process.exit(1);
    };

    std.process.exit(0);
}

pub const panic = std.debug.FullPanic(myPanic);

fn myPanic(msg: []const u8, first_trace_addr: ?usize) noreturn {
    _ = first_trace_addr;

    const init: std.process.Init = init_arg.?; //' orelse std.process.exit(1); //...............

    const allocator = init.arena.allocator();
    //const stdin = Io.File.stdin();
    //const stdout = Io.File.stdout();
    const stderr = Io.File.stderr();

    const error_text = std.fmt.allocPrint(allocator, "{s}\n", .{msg}) catch "Catastrophic failure";
    stderr.writeStreamingAll(init.io, error_text) catch {};

    std.process.exit(1);
}
