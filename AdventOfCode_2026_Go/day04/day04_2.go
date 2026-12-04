package day04

import (
	"strings"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart2() int {
	var result int = 0

	// var fileName string = "./day04/test_input_04.txt"
	var fileName string = "./day04/day04.txt"

	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		result = MinimumRequired(strings.Join(fileContent, ""))
	}
	
	return result
}
