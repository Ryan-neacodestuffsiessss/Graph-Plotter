using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GraphPlotter
{
    internal class Program
    {
        public static Graph graph = new Graph(65, 21);
        static void Main(string[] args)
        {
            Console.WriteLine("Input a parametric equation separated by spaces  (eg: x = 5 * t): ");
            Console.Write("\nx = ");
            string eqx = Console.ReadLine();
            Console.WriteLine("Input another parametric equation  (eg: y = t ** 2): ");
            Console.Write("\ny = ");
            string eqy = Console.ReadLine();

            (string xEquation, string yEquation) equation = (eqx, eqy);

            Console.Clear();
            graph.DrawGraph();
            graph.PlotGraph(equation);
            Console.ReadKey();
        }

        static List<double> QuadraticSolver(string equation)
        {
            List<double> solutions = new List<double>();
            string[] equationSplit = equation.Split(' ');
            for (int i = 0; i < equationSplit.Count(); i++)
            {
                if (equationSplit[i][0] == '+')
                {
                    equationSplit[i] = equationSplit[i].Substring(1);
                }
                else if (equationSplit[i][0] == '-')
                {

                }
            }
            double a = 0;
            if (equationSplit[0].Length == 3)
            {
                a = 1;
            }
            else
            {
                string buildA = "";
                for (int i = 0; i < equationSplit[0].Length - 3; i++)
                {
                    buildA += equationSplit[0][i];
                }
                a = double.Parse(buildA);
            }
            double b = 0;
            if (equationSplit[1].Length == 1)
            {
                b = 1;
            }
            else
            {
                string build = "";
                for (int i = 0; i < equationSplit[1].Length - 1; i++)
                {
                    build += equationSplit[1][i];
                }
                b = double.Parse(build);
            }
            double c = double.Parse(equationSplit[2]);

            solutions.Add((-b + Math.Sqrt(Math.Pow(b, 2.0) - 4.0 * a * c)) / (2.0 * a));
            solutions.Add((-b - Math.Sqrt(Math.Pow(b, 2.0) - 4.0 * a * c)) / (2.0 * a));

            return solutions;
        }   //OBSOLETE
    }
    public class Graph
    {
        public int y_axis, x_axis;
        public Graph(int x, int y)
        {
            y_axis = y;
            x_axis = x;
        }
        public void DrawGraph()
        {
            for (int i = 0; i < x_axis; i++)
            {
                if (i == x_axis / 2)
                {
                    Console.SetCursorPosition(x_axis - i, y_axis / 2 + 1);
                    Console.Write("+");
                }
                else
                {
                    Console.SetCursorPosition(x_axis - i, y_axis / 2 + 1);
                    Console.Write("-");
                }
            }
            for (int i = 0; i < y_axis; i++)
            {
                if (i == y_axis / 2)
                {
                    Console.SetCursorPosition(x_axis / 2 + 1, y_axis - i);
                    Console.Write("+");
                }
                else
                {
                    Console.SetCursorPosition(x_axis / 2 + 1, y_axis - i);
                    Console.Write("|");
                }
            }

        }
        public void PlotGraph((string xEquation, string yEquation) equation)
        {
            if (x_axis <= y_axis)
            {
                for (int t = -x_axis; t < x_axis; t++)
                {
                    PlotPoint(EvaluateEquation(t, equation));
                }
            }
            else
            {
                for (int t = -y_axis; t < y_axis; t++)
                {
                    PlotPoint(EvaluateEquation(t, equation));
                }
            }
        }
        private (int x, int y) EvaluateEquation(int input, (string xEquation, string yEquation) equation)
        {
            (double outx, double outy) answer = (0, 0);
            //(Stack<string> x, Stack<string> y) expression = ShuntingYard(equation);
            Stack<string> equationXstack = new Stack<string>();
            string[] splitEquationX = equation.xEquation.Split(' ');
            for (int i = 0; i < splitEquationX.Count(); i++)
            {
                switch (splitEquationX[i])
                {
                    case "*":
                        double operand1 = double.Parse(equationXstack.Pop());
                        double operand2;
                        if (splitEquationX[i + 1] == "t") operand2 = input;
                        else operand2 = double.Parse(splitEquationX[i + 1]);
                        i += 2;
                        answer.outx += operand1 * operand2;
                        break;
                    case "**":
                        operand1 = double.Parse(equationXstack.Pop());
                        operand2 = double.Parse(splitEquationX[i + 1]);
                        i += 2;
                        answer.outx += Math.Pow(operand1, operand2);
                        break;
                    case "+":
                        operand1 = double.Parse(equationXstack.Pop());
                        operand2 = double.Parse(splitEquationX[i + 1]);
                        i += 2;
                        answer.outx += operand1 + operand2;
                        break;
                    case "-":
                        operand1 = double.Parse(equationXstack.Pop());
                        operand2 = double.Parse(splitEquationX[i + 1]);
                        i += 2;
                        answer.outx += operand1 - operand2;
                        break;
                    case "/":
                        operand1 = double.Parse(equationXstack.Pop());
                        operand2 = double.Parse(splitEquationX[i + 1]);
                        i += 2;
                        answer.outx += operand1 / operand2;
                        break;
                    case "t":
                        equationXstack.Push(input.ToString());
                        break;
                    default:
                        equationXstack.Push(splitEquationX[i]);
                        break;
                }
            }
            Stack<string> equationYstack = new Stack<string>();
            string[] splitEquationY = equation.yEquation.Split(' ');
            for (int i = 0; i < splitEquationY.Count(); i++)
            {
                switch (splitEquationY[i])
                {
                    case "*":
                        double operand1 = double.Parse(equationYstack.Pop());
                        double operand2;
                        if (splitEquationY[i + 1] == "t") operand2 = input;
                        else operand2 = double.Parse(splitEquationY[i + 1]);
                        i += 2;
                        answer.outy += operand1 * operand2;
                        break;
                    case "**":
                        operand1 = double.Parse(equationYstack.Pop());
                        operand2 = double.Parse(splitEquationY[i + 1]);
                        i += 2;
                        answer.outy += Math.Pow(operand1, operand2);
                        break;
                    case "+":
                        operand1 = double.Parse(equationYstack.Pop());
                        operand2 = double.Parse(splitEquationY[i + 1]);
                        i += 2;
                        answer.outy += operand1 + operand2;
                        break;
                    case "-":
                        operand1 = double.Parse(equationYstack.Pop());
                        operand2 = double.Parse(splitEquationY[i + 1]);
                        i += 2;
                        answer.outy += operand1 - operand2;
                        break;
                    case "/":
                        operand1 = double.Parse(equationYstack.Pop());
                        operand2 = double.Parse(splitEquationY[i + 1]);
                        i += 2;
                        answer.outy += operand1 / operand2;
                        break;
                    case "t":
                        equationYstack.Push(input.ToString());
                        break;
                    default:
                        equationYstack.Push(splitEquationY[i]);
                        break;
                }
            }

            return ((int)answer.outx, (int)answer.outy);
        }
        private (Stack<string> x, Stack<string> y) ShuntingYard((string xEquation, string yEquation) equation)
        {
            (Stack<string> x, Stack<string> y) postfixExpression = (new Stack<string>(), new Stack<string>());

            //Convert x:
            string[] splitXEquation = equation.xEquation.Split(' ');
            Stack<string> operatorStack = new Stack<string>();
            foreach (string s in splitXEquation)
            {
                switch (s)
                {
                    case "":
                        break;
                    default:
                        break;
                }

            }

            return postfixExpression;
        }
        private void PlotPoint((int x, int y) coordinates)
        {
            if (coordinates.x > x_axis || coordinates.y > y_axis)
            {
                return;
            }
            try
            {
                if ((coordinates.x * coordinates.x) / coordinates.x > x_axis || (coordinates.y * coordinates.y) / coordinates.y > y_axis)
                {
                    return;
                }
            }
            catch (Exception)
            {
            }
            int left = ((coordinates.x) + 1 + (x_axis / 2));
            int top = ((-coordinates.y) + (y_axis / 2) + 1);
            if (left < 0 || top < 0)
            {
                return;
            }
            Console.SetCursorPosition(left, top);
            Console.Write("X");
        }
    }
}