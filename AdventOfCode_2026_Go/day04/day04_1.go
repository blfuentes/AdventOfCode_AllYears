package day04

import (
	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart1() int {
	var result int = 0

	// var fileName string = "./day04/test_input_04.txt"
	var fileName string = "./day04/day04.txt"

	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		for _, line := range fileContent {
			result += MinimumRequired(line)
		}
	}
	
	return result
}
