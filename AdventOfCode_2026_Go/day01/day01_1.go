package day01

import (
	"sort"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)

type kv struct {
	Key string
	Value int
}

func Executepart1() int {
	var result int = 0

	// var fileName string = "./day01/test_input_01.txt"
	var fileName string = "./day01/day01.txt"
	
	var ids = make(map[string]int, 6)

	if fileContent, err := utilities.ReadFileAsLines(fileName); err == nil {
		for _, number := range fileContent{
			if _, exists := ids[number]; exists {
				ids[number]++
			} else {
				ids[number] = 1
			}
		}
		var ss []kv
		for k, v := range ids {
			ss = append(ss, kv{k, v})
		}
		sort.Slice(ss, func(a, b int) bool {
			return ss[a].Value > ss[b].Value
		})
		result = 1
		for _, v := range ss[:3] {
			result *= utilities.StringToInt(v.Key)
		}

		return result
	}

	return result
}
