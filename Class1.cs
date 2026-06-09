using System;
using System.Diagnostics.CodeAnalysis;

public class Person
{
	public virtual string GetName()
	{
		return "Person";
	}
}
public class Student : Person
{
	public override string GetName()
	{
		return "Student";
	}
}
public class Teacher : Person
{
    public override string GetName()
    {
		return "Teacher";
    }
}
