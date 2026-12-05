package day05

import "math"

type Button interface {
	Press(state int) int
}

type SimpleButton struct {
	value int
}

func (b SimpleButton) Press(state int) int {
	if state == 0 {
		return b.value
	}
	return state*10 + b.value
}

type MulButton struct {
	value int
}

func (b MulButton) Press(state int) int {
	return state * b.value
}

type DivButton struct {
	value int
}

func (b DivButton) Press(state int) int {
	return state / b.value
}

type ReplaceButton struct {
	val1, val2 int
}

func (b ReplaceButton) Press(state int) int {
	replaced := 0

	if state == 0 {
		if b.val1 == 0 {
			return b.val2
		} else {
			return 0
		}
	}

	idx := 0
	for state > 0 {
		digit := state % 10
		state /= 10

		if digit == b.val1 {
			digit = b.val2
		}

		replaced += digit * int(math.Pow10(idx))
		idx ++
	}
	return replaced
}

type OctButton struct {
}

func (b OctButton) Press(state int) int {
	var octalValue = 0

	idx := 0
	for state > 0 {
		digit := state % 8
		state /= 8

		octalValue += digit * int(math.Pow10(idx))
		idx ++
	}

	return octalValue
}

type BkspButton struct {
}

func (b BkspButton) Press(state int) int {
	return state / 10
}