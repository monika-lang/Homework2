namespace Homework2
{
	internal class Program
	{

		static void ArrayFilter(int[] og_arr, int[] filter)
		{
			int[] arr = new int[og_arr.Length];
			int delay = 0;

			for (int i = 0; i < og_arr.Length; i++)
			{
				bool same = false;

				for (int j = 0; j < filter.Length; j++)
				{
					if (og_arr[i] == filter[j])
					{
						same = true; break;
					}

				}

				if (!same)
				{
					arr[i - delay] = og_arr[i];
				}
				else
				{
					delay++;
				}
			}

			for (int i = 0; i < arr.Length; i++)
			{
				if (arr[i] == 0)
				{
					og_arr[i] = -1;
				}
				else
				{
					og_arr[i] = arr[i];
				}
			}
		}

		static void uniqueArray(int[] arr)
		{
			Random r = new Random();


			for (int i = 0; i < arr.Length; i++)
			{

				int temp = r.Next(1, 20);
				bool unique = false;
				while (!unique)
				{
					int first_temp = temp;
					for (int j = 0; j < arr.Length; j++)
					{
						if (arr[j] == temp || temp == 0)
						{
							temp = r.Next(-20, 20);
							break;
						}
					}

					if (first_temp == temp)
					{
						unique = true;
					}
				}

				arr[i] = temp;

			}
		}

		static void sort(int[] arr)
		{

			int[] new_arr = new int[arr.Length];
			for (int i = 0; i < arr.Length; i++)
			{

				int lowest = 999999999;

				for (int z = 0; z < arr.Length; z++)
				{
					bool same = false;
					for (int p = 0; p < arr.Length; p++)
					{
						if (new_arr[p] == arr[z])
						{
							same = true; break;
						}
					}


					if (lowest > arr[z] && !same)
					{
						lowest = arr[z];
					}
				}

				for (int l = 0; l < new_arr.Length; l++)
				{
					if ((new_arr[l] == 0))
					{
						new_arr[l] = lowest;
						break;
					}

				}


			}

			for (int i = 0; i < arr.Length; i++)
			{
				arr[i] = new_arr[i];
			}
		}

		static void SwitchColumn(int[][] array2d, int first_column, int second_column)
		{
			int[] first_col = new int[array2d.Length];
			int[] second_col = new int[array2d.Length];

			for (int i = 0; i < array2d.Length; i++)
			{
				first_col[i] = array2d[i][first_column];
				second_col[i] = array2d[i][second_column];
			}

            for (int i = 0; i < array2d.Length; i++)
			{
				array2d[i][first_column] = second_col[i];
                array2d[i][second_column] = first_col[i];
            }

        }
		static void PrintArray(int[] arr)
		{
			Console.WriteLine("-------------------------------------------");
			Console.WriteLine();
			for (int i = 0; i < arr.Length; i++)
			{
				Console.Write("{0} ", arr[i]);
			}
			Console.WriteLine();
			Console.WriteLine();
			Console.WriteLine("-------------------------------------------");
			Console.WriteLine();
			Console.WriteLine();
			Console.WriteLine();
		}

		static void Print2dArray(int[][] arr)
		{
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine();
			for (int i = 0; i < arr.Length; i++)
			{
				for (int j = 0; j < arr[i].Length; j++)
				{
                    Console.Write("{0} ", arr[i][j]);
                }
                Console.WriteLine();
			}
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
        }
		static void Main(string[] args)
		{
			Random r = new Random();


			int[] og_arr = new int[10];

			uniqueArray(og_arr);

			PrintArray(og_arr);

			int[] filter = new int[4];

			for (int i = 0; i < filter.Length; i++)
			{
				filter[i] = og_arr[r.Next(0, 10)];
			}

			PrintArray(filter);

			ArrayFilter(og_arr, filter);

			PrintArray(og_arr);


			int[] array = new int[10];

			uniqueArray(array);

			PrintArray(array);

			sort(array);
			PrintArray(array);

			int[] count_array = new int[15];

			for (int i = 0; i < count_array.Length; i++)
			{
				count_array[i] = r.Next(1, 16);
			}

			PrintArray(count_array);

			Console.WriteLine("Enter the number you wish to count appearances in the array: ");

			int numb = Convert.ToInt32(Console.ReadLine());

			int count = 0;

			for (int i = 0; i < count_array.Length; i++)
			{
				if (count_array[i] == numb) count++;
			}

            Console.WriteLine("The number {0} appears in the array {1} times.", numb, count);

			int[][] array_2d = new int[10][];

			for (int i = 0; i < array_2d.Length; i++)
			{
				array_2d[i] = new int[10];

				uniqueArray(array_2d[i]);
			}

			Print2dArray(array_2d);

            Console.WriteLine("Enter two numbers of the columns (0-9): ");

			int first = Convert.ToInt32(Console.ReadLine());
			int second = Convert.ToInt32(Console.ReadLine());

			SwitchColumn(array_2d, first, second);

			Print2dArray(array_2d);

		}
	}
}
