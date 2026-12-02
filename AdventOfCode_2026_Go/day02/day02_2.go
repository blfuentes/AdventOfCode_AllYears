package day02

import (
	"slices"
	"strings"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart2() int {
	var result int = 0

	// var fileName string = "./day02/test_input_02.txt"
	var fileName string = "./day02/day02.txt"
	pattern := "roygbv"
	sortPattern := "rvbgyo"

	if fileContent, err := utilities.ReadFileAsText(fileName); err == nil {
		var currentIdx int = 0
		var index int = 0
		
		runes := []rune(fileContent)
		slices.SortFunc(runes, func(a, b rune) int {
			return strings.IndexRune(sortPattern, a) - strings.IndexRune(sortPattern, b)
		})

		for _, i := range runes {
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
