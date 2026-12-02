package day02

import (
	"strings"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart1() int {
	var result int = 0

	// var fileName string = "./day02/test_input_02.txt"
	var fileName string = "./day02/day02.txt"
	pattern := "roygbv"

	if fileContent, err := utilities.ReadFileAsText(fileName); err == nil {
		var currentIdx int = 0
		var index int = 0
		for _, i := range fileContent {
			index = strings.IndexRune(pattern, i)
			if currentIdx >= index {
				result += len(pattern) + index - currentIdx
			} else {
				result += index - currentIdx
			}
			currentIdx = index
		}
		return result
	}

	return result
}
