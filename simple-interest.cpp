#include <iostream>
using namespace std;

int main() {
    double principal, rate, time, simpleInterest;

    cout << "Simple Interest Calculator" << endl;

    cout << "Enter Principal Amount: ";
    cin >> principal;

    cout << "Enter Rate of Interest (%): ";
    cin >> rate;

    cout << "Enter Time (Years): ";
    cin >> time;

    // Calculate Simple Interest
    simpleInterest = (principal * rate * time) / 100;

    cout << "\n----- Result -----" << endl;
    cout << "Principal = " << principal << endl;
    cout << "Rate = " << rate << "%" << endl;
    cout << "Time = " << time << " years" << endl;
    cout << "Simple Interest = " << simpleInterest << endl;

    return 0;
}
