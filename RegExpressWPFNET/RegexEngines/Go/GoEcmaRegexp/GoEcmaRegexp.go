package main

import (
	"bufio"
	"encoding/json"
	"fmt"
	"io"
	"os"

	//
	context "context"

	goEcmaRegexp "github.com/faustbrian/go-ecma-regexp"
)

type inputStruct struct {
	Pattern string
	Text    string
	Flags   string
}

type outputStruct struct {
	Names   []string
	Matches [][]int
}

func main() {

	var err error

	reader := bufio.NewReader(os.Stdin)
	input_text, err := reader.ReadString(0)
	if err != nil && err != io.EOF {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	//fmt.Printf("Input text: {%s}\n", input_text)

	var input inputStruct

	err = json.Unmarshal([]byte(input_text), &input)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	flags := input.Flags
	compile_options := goEcmaRegexp.DefaultCompileOptions() // TODO: options

	program, err := goEcmaRegexp.Compile(input.Pattern, flags, compile_options)
	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	ctx := context.Background()
	match_options := goEcmaRegexp.DefaultMatchOptions()

	results, err := program.FindAll(ctx, input.Text, match_options)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	var matches [][]int

	for _, result := range results {
		//capture0 := result.Full()

		var groups []int

		for _, capture := range result.Captures() {
			if !capture.Participated() {
				groups = append(groups, -1, -1)
			} else {
				groups = append(groups, capture.Span().Start.Byte, capture.Span().End.Byte)
			}
		}

		matches = append(matches, groups)
	}

	var names []string

	for name, indices := range program.CaptureNameIndices() {

		for _, index := range indices {
			for index >= len(names) {
				names = append(names, "")
			}
			names[index] = name
		}
	}

	var output outputStruct
	output.Names = names
	output.Matches = matches

	output_json, err := json.Marshal(output)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	fmt.Printf("%s\n", output_json)
}
