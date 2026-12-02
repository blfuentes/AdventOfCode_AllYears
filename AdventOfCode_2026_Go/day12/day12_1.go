package day12

import (
	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

type Region struct {
	X, Y  int
	ToFit [6]int
}

func Executepart1() int {
	var result int = 0

	// var fileName string = "./day12/test_input_12.txt"
	var fileName string = "./day12/day12.txt"
	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		return len(fileContent)
	}

	return result
}
