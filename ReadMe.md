# 简介
该项目是参考[TheSuperTinyCompiler](https://github.com/jamiebuilds/the-super-tiny-compiler)实现的一个Lisp到C系的编译器. 它仅能处理函数调用, 数字字面量和字符串字面量, 旨在理解编译器的流水线架构.

# 架构
Compiler.cs里包含了所有逻辑, Entrypoint里是入口, 是Compiler类的使用流程. 其余文件是辅助类型的定义.

# 使用
``` powershell
dotnet run --project Compilers
```
