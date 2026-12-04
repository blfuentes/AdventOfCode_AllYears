package day04

func MinimumRequired(input string) int {
	found := false
	min := 1

	for !found {
		toCheck := make([]rune, min)
		for i, c := range input {
			found = true
			var index = i % min
			if c != '?' {
				if toCheck[index] == 0 {
					toCheck[index] = c
				} else if toCheck[index] != c {
					found = false
					break
				}
			}
		}
		if !found {
			min++
		}
	}

	return min
}