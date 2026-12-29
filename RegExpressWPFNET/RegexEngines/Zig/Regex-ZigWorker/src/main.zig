const std = @import("std");
const Io = std.Io;
const json = std.json;

//const Regex_ZigWorker = @import("Regex_ZigWorker");

const regex_zig = @import("regex_zig");

const INPUT_TYPE = struct {
    pattern: []const u8,
    text: []const u8,
    options: OPTIONS_TYPE = .{},
};

const OPTIONS_TYPE = struct {
    ignore_case: bool = false,
    utf8: bool = false,
    unicode: bool = true,
    multi_line: bool = false,
    dot_all: bool = false,
    extended: bool = false,

    dialect: ?[]const u8 = null,
    engine: ?[]const u8 = null,
    pcre_options: ?PCRE_OPTIONS_TYPE = null,
    limits: ?LIMITS_TYPE = null,
};

const LIMITS_TYPE = struct {
    max_pattern_len: ?usize,
    max_depth: ?u32,
    max_repeat: ?u32,
    max_program_len: ?usize,
    max_capture_bytes: ?usize,
    max_steps: ?u64,
    max_stack: ?usize,
    max_dfa_cache: ?usize,
};

const PCRE_OPTIONS_TYPE = struct {
    dollar_endonly: bool = false,
    ascii_digits: bool = false,
    whole: ?[]const u8,
};

const OUTPUT_TYPE = struct {
    names: ?[]const ?[]const u8,
    matches: ?[]const []const i32,
};

pub fn main1(init: std.process.Init) !void {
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

    var compile_options: regex_zig.Options = .{};
    compile_options.ignore_case = options.ignore_case;
    compile_options.utf8 = options.utf8;
    compile_options.unicode = options.unicode;
    compile_options.multi_line = options.multi_line;
    compile_options.dot_all = options.dot_all;
    compile_options.extended = options.extended;

    if (options.dialect) |d| {
        if (std.mem.eql(u8, d, "oniguruma")) {
            compile_options.dialect = .oniguruma;
        } else if (std.mem.eql(u8, d, "pcre")) {
            compile_options.dialect = .pcre;
        } else if (std.mem.eql(u8, d, "perl")) {
            compile_options.dialect = .perl;
        } else if (std.mem.eql(u8, d, "posix_bre")) {
            compile_options.dialect = .posix_bre;
        } else if (std.mem.eql(u8, d, "posix_ere")) {
            compile_options.dialect = .posix_ere;
        } else if (std.mem.eql(u8, d, "rust")) {
            compile_options.dialect = .rust;
        } else {
            std.debug.panic("Invalid dialect: '{s}'", .{d});
            @panic("Invalid dialect");
        }
    }

    if (options.engine) |e| {
        if (std.mem.eql(u8, e, "auto")) {
            compile_options.engine = .auto;
        } else if (std.mem.eql(u8, e, "backtrack")) {
            compile_options.engine = .backtrack;
        } else if (std.mem.eql(u8, e, "dfa")) {
            compile_options.engine = .dfa;
        } else if (std.mem.eql(u8, e, "pike")) {
            compile_options.engine = .pike;
        } else {
            std.debug.panic("Invalid engine: '{s}'", .{e});
            @panic("Invalid engine");
        }
    }

    if (options.limits) |l| {
        if (l.max_capture_bytes) |v| compile_options.limits.max_capture_bytes = v;
        if (l.max_depth) |v| compile_options.limits.max_depth = v;
        if (l.max_dfa_cache) |v| compile_options.limits.max_dfa_cache = v;
        if (l.max_pattern_len) |v| compile_options.limits.max_pattern_len = v;
        if (l.max_program_len) |v| compile_options.limits.max_program_len = v;
        if (l.max_repeat) |v| compile_options.limits.max_repeat = v;
        if (l.max_stack) |v| compile_options.limits.max_stack = v;
        if (l.max_steps) |v| compile_options.limits.max_steps = v;
    }

    if (options.pcre_options) |o| {
        compile_options.pcre.ascii_digits = o.ascii_digits;
        compile_options.pcre.dollar_endonly = o.dollar_endonly;
        if (o.whole) |w| {
            if (std.mem.eql(u8, w, "none")) {
                compile_options.pcre.whole = .none;
            } else if (std.mem.eql(u8, w, "word")) {
                compile_options.pcre.whole = .word;
            } else if (std.mem.eql(u8, w, "line")) {
                compile_options.pcre.whole = .line;
            } else {
                std.debug.panic("Invalid whole: '{s}'", .{w});
                @panic("Invalid whole");
            }
        }
        compile_options.pcre.whole = o.whole;
    }

    var re = try regex_zig.Regex.compile(allocator, pattern, compile_options, null);
    var searcher = try re.searcher(allocator);
    var matches = searcher.matches(text);

    var matches_arr: std.ArrayList([]i32) = .empty;

    while (try matches.next()) |match| {
        var groups_arr: std.ArrayList(i32) = .empty;

        for (0..re.groupCount() + 1) |group_index| {
            const group = match.group(@intCast(group_index));

            if (group) |g| {
                try groups_arr.append(allocator, @intCast(g[0]));
                try groups_arr.append(allocator, @intCast(g[1]));
            } else {
                try groups_arr.append(allocator, -1);
                try groups_arr.append(allocator, -1);
            }
        }

        try matches_arr.append(allocator, groups_arr.items);
    }

    var names: std.ArrayList(?[]const u8) = .empty;

    for (re.groupNames()) |name| {
        // if not cloned, names are overwritten
        // TODO: clarify
        var name_clone: std.ArrayList(u8) = .empty;
        try name_clone.appendSlice(allocator, name.name);
        const group_index = name.index;

        //std.debug.print("NAME {s} {any}\n", .{ name_clone.items, group_index });

        // Note. 'names.resize' does not initialize elements to null
        if (group_index > names.items.len) {
            try names.appendNTimes(allocator, null, group_index - names.items.len);
        }

        names.items[group_index - 1] = name_clone.items;
    }

    const output_object: OUTPUT_TYPE = .{ .names = names.items, .matches = matches_arr.items };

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
