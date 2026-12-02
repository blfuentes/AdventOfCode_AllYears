package day11

import (
	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart2() int {
	var result int = 0

	// var fileName string = "./day11/test_input_11b.txt"
	var fileName string = "./day11/day11.txt"
	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		return len(fileContent)
	}

	return result
}
