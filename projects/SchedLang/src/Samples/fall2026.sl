/* Fall 2026 timetable - BS Computer Science */

teacher Ali   "Dr. Ali Khan"     max 9;
teacher Sara  "Ms. Sara Ahmed"   max 9;
teacher Bilal "Mr. Bilal Hassan" max 6;

room R1   capacity 50;
room R2   capacity 50;
room Lab1 capacity 40;

section BCS5A size 45;
section BCS5B size 38;

course CC  "Compiler Construction" credit 3 teacher Ali;
course DB  "Database Systems"      credit 3 teacher Sara;
course AI  "Artificial Intelligence" credit 3 teacher Bilal;

schedule BCS5A {
    mon 08:30 - 10:00 : CC in R1;
    wed 08:30 - 10:00 : CC in R1;
    mon 10:00 - 11:30 : DB in R2;
    thu 10:00 - 11:30 : DB in R2;
    tue 11:30 - 13:00 : AI in R1;
    fri 11:30 - 13:00 : AI in R1;
}

schedule BCS5B {
    tue 08:30 - 10:00 : CC in R2;
    thu 08:30 - 10:00 : CC in R2;
    mon 11:30 - 13:00 : DB in Lab1;
    wed 11:30 - 13:00 : DB in Lab1;
    tue 14:00 - 15:30 : AI in R1;
    thu 14:00 - 15:30 : AI in R1;
}
