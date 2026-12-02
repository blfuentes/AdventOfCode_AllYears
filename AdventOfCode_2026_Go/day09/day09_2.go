package day09

import (
	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)


func Executepart2() int {
	var result int = 0

	// var fileName string = "./day09/test_input_09.txt"
	var fileName string = "./day09/day09.txt"
	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		return len(fileContent)
	}

	return result
}
