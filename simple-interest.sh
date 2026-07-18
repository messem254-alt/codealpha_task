#!/bin/bash

# Simple Interest Calculator

echo "Simple Interest Calculator"

echo "Enter the Principal Amount:"
read principal

echo "Enter the Rate of Interest (%):"
read rate

echo "Enter the Time (Years):"
read time

# Calculate Simple Interest
simple_interest=$(echo "scale=2; ($principal * $rate * $time) / 100" | bc)

echo "Simple Interest = $simple_interest"
