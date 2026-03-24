using System;
using System.Diagnostics;
using System.Threading;

namespace ThreadSumSharp
{
    class Program
    {
        private static readonly int dim = 500_000_000;
        private static readonly int threadNum = 32;
        //1791
        //1005
        //

        private readonly Thread[] thread = new Thread[threadNum];

        static void Main(string[] args)
        {
            Program main = new Program();
            main.InitArr();
            main.arr[5754860] = -1;
            Stopwatch sw = new Stopwatch();

            sw.Start();
            /*long minIndx = main.PartMin(0, dim);
            Console.WriteLine(minIndx);
            Console.WriteLine(sw.ElapsedMilliseconds);
            sw.Reset();
            minIndx = 0;
            sw.Start();*/
            long minIndx = main.ParallelMin();
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);
            Console.WriteLine(minIndx);
            Console.WriteLine(main.arr[minIndx]);
            Console.ReadKey();
        }

        private int threadCount = 0;

        private long ParallelMin()
        {
            int step = arr.Length / threadNum;
            int currenttarterIndx = 0;
            for (int i = 0; i < threadNum; i++)
            {
                thread[i] = new Thread(StarterThread);
                thread[i].Start(new Bound(currenttarterIndx, currenttarterIndx+step));
                currenttarterIndx += step;
            }

            lock (lockerForCount)
            {
                while (threadCount < threadNum)
                {
                    Monitor.Wait(lockerForCount);
                }
            }
            return minIndx;
        }

        private readonly int[] arr = new int[dim];


        private void InitArr()
        {
            for (int i = 0; i < dim; i++)
            {
                arr[i] = i;
            }
        }

        class Bound
        {
            public Bound(int startIndex, int finishIndex)
            {
                StartIndex = startIndex;
                FinishIndex = finishIndex;
            }

            public int StartIndex { get; set; }
            public int FinishIndex { get; set; }
        }

        private readonly object lockerForSum = new object();
        private void StarterThread(object param)
        {
            if (param is Bound)
            {
                long sum = PartMin((param as Bound).StartIndex, (param as Bound).FinishIndex);

                lock (lockerForSum)
                {
                    GetMinFromThread(sum);
                }
                IncThreadCount();
            }
        }

        private readonly object lockerForCount = new object();
        private void IncThreadCount()
        {
            lock (lockerForCount)
            {
                threadCount++;
                Monitor.Pulse(lockerForCount);
            }
        }

        private long minIndx = 0;
        public void GetMinFromThread(long minIndx)
        {
            this.minIndx = arr[minIndx] < arr[this.minIndx] ? minIndx : this.minIndx;
        }

        public long PartMin(int startIndex, int finishIndex)
        {
            long minIndx = startIndex;
            for (int i = startIndex+1; i < finishIndex; i++)
            {
                if(arr[i] < arr[minIndx]) minIndx = i;
            }
            return minIndx;
        }
    }
}
