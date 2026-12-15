# MiniScript

MiniScript is my final project for CSC260. It's a small interpreter I built using C# and Windows Forms to understand how a programming language works and how different classes work together.

You can write code on the left, see how it is broken down into a tree on the right, and see the output at the bottom.

## What it can do

- Store and update variables
- Add, subtract, multiply and divide
- Use parentheses and negative numbers
- Compare values
- Run if/else statements and while loops
- Print results and display errors

## How to run it

1. Open `MiniScript.sln` in Visual Studio.
2. Make sure you have .NET 10 and Windows Forms support installed.
3. Press F5 to start the application.
4. Click Run to execute the code.

## Example

```text
x = 1;
while (x <= 5) {
    print x;
    x = x + 1;
}
```

## Output

```text
1
2
3
4
5
```

## Limitations

MiniScript only works with whole numbers. It also has a step limit to prevent infinite loops from running forever.
