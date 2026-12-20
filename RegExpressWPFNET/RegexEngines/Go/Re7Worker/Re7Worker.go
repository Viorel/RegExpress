package main

import (
	"bufio"
	json "encoding/json"
	"fmt"
	"io"
	"os"

	re7 "github.com/tom96da/re7"
	es "github.com/tom96da/re7/es"
)

type inputStruct struct {
	Syntax  string
	Pattern string
	Text    string

	Posix   bool
	Longest bool
	Literal bool

	IgnoreCase  bool
	Multiline   bool
	DotAll      bool
	Unicode     bool
	Global      bool
	Sticky      bool
	HasIndices  bool
	UnicodeSets bool
}

type outputStruct struct {
	Names   []string
	Matches [][]int
}

func DoRegexp(input inputStruct) {
	var err error
	var output outputStruct

	pattern := input.Pattern

	if input.Literal {
		pattern = re7.QuoteMeta(pattern)
	}

	var re *re7.Regexp

	if input.Posix {
		fmt.Fprintln(os.Stderr, "POSIX not supported yet")
		return
	} else {
		re, err = re7.Compile(pattern)
	}

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	if input.Longest {
		re.Longest()
	}

	names := re.SubexpNames() // []string
	//fmt.Printf( "names: %q\n", names)

	matches := re.FindAllStringSubmatchIndex(input.Text, -1) // [][]int
	//fmt.Printf( "matches: %d\n", matches)

	output.Names = names
	output.Matches = matches

	output_json, err := json.Marshal(output)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	fmt.Printf("%s\n", output_json)
}

func DoEcma(input inputStruct) {
	var err error
	var output outputStruct

	pattern := input.Pattern

	if input.Literal {
		pattern = es.Escape(pattern)
	}

	var re *es.Regexp

	var flags es.Flag = 0

	if input.IgnoreCase {
		flags |= es.IgnoreCase
	}
	if input.Multiline {
		flags |= es.Multiline
	}
	if input.DotAll {
		flags |= es.DotAll
	}
	if input.Unicode {
		flags |= es.Unicode
	}
	if input.Global {
		flags |= es.Global
	}
	if input.Sticky {
		flags |= es.Sticky
	}
	if input.HasIndices {
		flags |= es.HasIndices
	}
	if input.UnicodeSets {
		flags |= es.UnicodeSets
	}

	re, err = es.Compile(pattern, flags)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	names := re.Regexp().SubexpNames() // []string
	//fmt.Printf( "names: %q\n", names)

	matches := re.Regexp().FindAllStringSubmatchIndex(input.Text, -1) // [][]int
	//fmt.Printf( "matches: %d\n", matches)

	output.Names = names
	output.Matches = matches

	output_json, err := json.Marshal(output)

	if err != nil {
		fmt.Fprintln(os.Stderr, err)

		return
	}

	fmt.Printf("%s\n", output_json)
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

	switch input.Syntax {
	case "regexp":
		DoRegexp(input)
	case "ecma":
		DoEcma(input)
	default:
		fmt.Fprintf(os.Stderr, "Invalid syntax: '%s'\n", input.Syntax)
		return
	}
}
