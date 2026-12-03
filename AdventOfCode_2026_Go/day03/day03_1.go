package day03

import (
	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

func Executepart1() int {
	var result int = 0

	// var fileName string = "./day03/test_input_03.txt"
	var fileName string = "./day03/day03.txt"
	if lines, err := utilities.ReadFileAsLines(fileName); err == nil {
		for row, line := range lines {
			for col, c := range line {
				if c == '#' {
					d := 1
					for d <= (len(line) - row) {
						if row + d < len(lines) && col + d < len(line){
							if lines[row][col+d] == '#' &&
								lines[row+d][col+d] == '#' &&
								lines[row+d][col] == '#' {
									result++;
								}
						}
						d++
					}
				}
			}
		}
		return result
	}

	return result
}
