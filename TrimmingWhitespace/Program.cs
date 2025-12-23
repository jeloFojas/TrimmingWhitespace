namespace TrimmingWhitespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
			string original = "   Hello World!   ";

			Console.WriteLine($"Original Text\t\t\t: {original}");
			Console.WriteLine();

			// Removes all leading and trailing whitespace
			string trimmed = original.Trim();
			Console.WriteLine($"Using Trim Property\t\t: {trimmed}");
			Console.WriteLine();
			// Output: "Hello World!"

			// Removes only the leading whitespace (start of string)
			string startOnly = original.TrimStart();
			Console.WriteLine($"Using TrimStart Property\t: {startOnly}");
			Console.WriteLine();
			// Output: "Hello World!   \n"

			// Removes only the trailing whitespace (end of string)
			string endOnly = original.TrimEnd();
			Console.WriteLine($"Using TrimEnd Property\t\t: {endOnly}");
			Console.WriteLine();
			// Output: "   Hello World!"
		}
	}
}
