package day03

import (
	"sort"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

type coord struct {
	row int
	col int
}

func Executepart2() int {
	var result int = 0

	// var fileName string = "./day03/test_input_03.txt"
	var fileName string = "./day03/day03.txt"
	var threemap = make(map[coord] bool)
	if lines, err := utilities.ReadFileAsLines(fileName); err == nil {
		for row, line := range lines {
			for col, c := range line {
				if c == '#' {	
					threemap[coord{ row: row, col: col }] = true
				}
			}
		}

		var trees = make([]coord, len(threemap))
		c := 0
		for t, _ := range threemap {
			trees[c] = t
			c++
		}
		sort.Slice(trees, func(i, j int) bool {
			if trees[i].row != trees[j].row {
				return trees[i].row < trees[j].row
			}
			return trees[i].col < trees[j].col
		})
		
		for i := 0; i < len(trees) - 1; i++ {
			tree1 := trees[i]
			for j := i + 1; j < len(trees) - 1; j++ {
				tree2 := trees[j]
				dr, dc := tree2.row - tree1.row, tree2.col - tree1.col

				if dc > 0 {
					tree3 := coord{ row: tree1.row + dc, col: tree1.col - dr }
					tree4 := coord{ row: tree2.row + dc, col: tree2.col - dr }

					if threemap[tree1] && threemap[tree2] && threemap[tree3] && threemap[tree4] {
						result++
					}
				}
			}
		}

		return result
	}

	return result
}
