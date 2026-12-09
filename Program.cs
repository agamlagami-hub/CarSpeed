public class Program
{

    public static void Main()
    {
        int[] speeds = {80, 50, 79, 90, 20, 100, 25};
        speeds = GetAllStatus(speeds, 70, 30);
        for (int i = 0; i < speeds.Length; i++)
        {
            Console.Write(speeds[i] + ",");
        }
    }
    public static int GetStatus(int speed, int max, int min)
    {
        if (speed >= max + 10)
        {
            return 1;
        }

        if (speed <= min - 10)
        {
            return -1;
        }

        return 0;
    }

    public static int[] GetAllStatus(int[] speeds, int max, int min)
    {
        for (int i = 0; i < speeds.Length; i++)
        {
            speeds[i] = GetStatus(speeds[i], max, min);
        }
        return speeds;
    }
}