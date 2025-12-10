using System;
using Xunit;

namespace _2025_12_10_P1
{
	public class Calculator
	{
		public int Add(int a, int b) => a + b;

		public int Divide(int a, int b)
		{
			if (b == 0)
				throw new DivideByZeroException();

			return a / b;
		}
	}

	
	public class CalculatorTests
	{
		[Fact]
		public void Add_ReturnsCorrectValue()
		{
			var calc = new Calculator();
			Assert.Equal(5, calc.Add(2, 3));
		}

		[Fact]
		public void Divide_ByZero_ThrowsException()
		{
			var calc = new Calculator();
			Assert.Throws<DivideByZeroException>(() => calc.Divide(10, 0));
		}
	}
}
