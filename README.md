# MiniScript

MiniScript is my final project for CSC260. It's a small Windows app that runs a simple programming language. So far, it can store numbers in variables, add and subtract them, and print the results.

The idea is to see how C# classes can work together to run a program. The tree on the right shows how MiniScript breaks up the code.

## How to run it

1. Open `MiniScript.sln` in Visual Studio on Windows. You'll need the .NET 10 SDK and Windows Forms support.
2. Press F5 to open the app.
3. Click **Run** to try the example that's already in the editor.

## Example

```text
x = 10;
y = x + 5;
print y;
print y - 3;
```

You should see this at the bottom of the window.

```text
15
12
```

Try changing `x` to a different number and clicking **Run** again. Each statement needs a semicolon at the end, and variables start fresh every time you run the code.

Right now, MiniScript only works with whole numbers. Multiplication, division, if/else statements and loops are still on my list.
