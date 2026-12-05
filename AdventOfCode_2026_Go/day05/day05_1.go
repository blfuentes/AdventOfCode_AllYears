package day05

import (
	"strings"

	"github.com/blfuentes/AdventOfCode_2026_Go/utilities"
)



func Executepart1() int {
	var result int = 0

	// var fileName string = "./day05/test_input_05.txt"
	var fileName string = "./day05/day05.txt"
	if fileContent, err := utilities.ReadFileAsText(fileName); err == nil {
		buttons := strings.Split(fileContent, " ")
		microwave := make([]Button, len(buttons))

		for i, button := range buttons {
			switch {
			case strings.Contains(button, "bksp"):
				microwave[i] = BkspButton{}
			case strings.Contains(button, "oct"):
				microwave[i] = OctButton{}
			case button[2] == '-':
				microwave[i] = ReplaceButton{
					val1: int(button[1] - '0'),
					val2: int(button[4] - '0'),
				}
			case button[1] == '*':
				microwave[i] = MulButton{ value: int(button[2] - '0') }
			case button[1] == '/':
				microwave[i] = DivButton{ value: int(button[2] - '0') }
			default:
				microwave[i] = SimpleButton{ value: int(button[1] - '0') }
			}
		}

		deep := 3
		var values = utilities.NewSet[int]()
		var currentValues []int
		currentValues = append(currentValues, 0)
		for ;deep > 0; deep-- {
			newValues := make([]int, 0)
			for _, button := range microwave {
				for _, state := range currentValues {
					v := button.Press(state)
					newValues = append(newValues, v)
					values.Add(v)
				}
			}
			currentValues = newValues
		}

		for _, v := range values.Values() {
			result += v
		}
	}

	return result
}
