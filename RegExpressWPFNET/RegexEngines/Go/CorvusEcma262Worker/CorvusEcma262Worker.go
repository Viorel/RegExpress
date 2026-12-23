package main

import (
	"bufio"
	json "encoding/json"
	"fmt"
	"io"
	"os"
	"time"

	ecmaregex "github.com/corvus-dotnet/corvus-regex-ecma262-go"
)

type inputStruct struct {
	Pattern string
	Text    string
	Options inputOptions
}

type inputOptions struct {
	HasIndices  bool
	Global      bool
	IgnoreCase  bool
	Multiline   bool
	DotAll      bool
	Unicode     bool
	UnicodeSets bool
	Sticky      bool

	TimeoutNs      *int64
	UnicodeVersion *string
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

	//fmt.Printf("Input struct: {%+v}\n", input)

	flags := ecmaregex.Flags{
		HasIndices:  input.Options.HasIndices,
		Global:      input.Options.Global,
		IgnoreCase:  input.Options.IgnoreCase,
		Multiline:   input.Options.Multiline,
		DotAll:      input.Options.DotAll,
		Unicode:     input.Options.Unicode,
		UnicodeSets: input.Options.UnicodeSets,
		Sticky:      input.Options.Sticky,
	}

	options := ecmaregex.Options{Flags: flags}

	if input.Options.TimeoutNs != nil {
		options.MatchTimeout = time.Duration(*input.Options.TimeoutNs)
	}

	if input.Options.UnicodeVersion != nil {
		switch uv := *input.Options.UnicodeVersion; uv {
		case "UnicodeDefault":
			options.UnicodeVersion = ecmaregex.UnicodeDefault
		case "Unicode13":
			options.UnicodeVersion = ecmaregex.Unicode13
		case "Unicode17":
			options.UnicodeVersion = ecmaregex.Unicode17
		case "Unicode18":
			options.UnicodeVersion = ecmaregex.Unicode18
		case "UnicodeLatest":
			options.UnicodeVersion = ecmaregex.UnicodeLatest
		default:
			fmt.Fprintf(os.Stderr, "Invalid UnicodeVersion: '%s'\n", uv)
			return
		}
	}

	re, err := ecmaregex.CompileOptions(input.Pattern, options)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	names := re.SubexpNames() // []string
	//fmt.Printf( "names: %q\n", names)

	matches := re.FindAllStringSubmatchIndex(input.Text, -1) // [][]int

	output := outputStruct{Names: names, Matches: matches}

	output_json, err := json.Marshal(output)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	fmt.Printf("%s\n", output_json)

}
