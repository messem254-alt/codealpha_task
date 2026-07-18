package main

import (
	"fmt"
)

func main() {
	var principal, rate, time float64

	fmt.Println("Simple Interest Calculator")

	fmt.Print("Enter Principal Amount: ")
	fmt.Scan(&principal)

	fmt.Print("Enter Rate of Interest (%): ")
	fmt.Scan(&rate)

	fmt.Print("Enter Time (Years): ")
	fmt.Scan(&time)

	// Calculate Simple Interest
	simpleInterest := (principal * rate * time) / 100

	fmt.Println("\n----- Result -----")
	fmt.Printf("Principal: %.2f\n", principal)
	fmt.Printf("Rate: %.2f%%\n", rate)
	fmt.Printf("Time: %.2f years\n", time)
	fmt.Printf("Simple Interest: %.2f\n", simpleInterest)
}
