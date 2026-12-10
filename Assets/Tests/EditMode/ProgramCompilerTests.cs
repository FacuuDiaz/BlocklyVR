using System.Collections.Generic;
using BlocklyVR.Program;
using NUnit.Framework;

namespace BlocklyVR.Tests
{
    public class ProgramCompilerTests
    {
        // Mismo orden que PathMovement.ActionsAvailables y PathTutorialMovement.TutorialActionsAvailables.
        private enum TestAction { Stop, Move, TurnRight, TurnLeft }

        private static ProgramNode Block(string name, string instruction) => new ProgramNode(name, instruction);

        [Test]
        public void Compile_KeepsBlockOrder()
        {
            var nodes = new[]
            {
                Block("Move", "Move"),
                Block("TurnLeft (1)(Clone)", "TurnLeft"),
                Block("Move (2)", "Move"),
                Block("TurnRight", "TurnRight"),
            };

            List<TestAction> actions = ProgramCompiler.Compile<TestAction>(nodes);

            CollectionAssert.AreEqual(
                new[] { TestAction.Move, TestAction.TurnLeft, TestAction.Move, TestAction.TurnRight },
                actions);
        }

        [Test]
        public void Compile_SkipsAndReportsUnknownBlocks()
        {
            var unknown = new List<string>();
            var nodes = new[] { Block("Move", "Move"), Block("Decoracion", null), Block("TurnLeft", "TurnLeft") };

            List<TestAction> actions = ProgramCompiler.Compile<TestAction>(nodes, n => unknown.Add(n.Name));

            CollectionAssert.AreEqual(new[] { TestAction.Move, TestAction.TurnLeft }, actions);
            CollectionAssert.AreEqual(new[] { "Decoracion" }, unknown);
        }

        [Test]
        public void Compile_EmptyOrNullProgram_ReturnsNoActions()
        {
            Assert.IsEmpty(ProgramCompiler.Compile<TestAction>(new ProgramNode[0]));
            Assert.IsEmpty(ProgramCompiler.Compile<TestAction>(null));
        }

        [Test]
        public void ToCode_MatchesPreviousVisualizerFormat()
        {
            var nodes = new[] { Block("Move (1)(Clone)", "Move"), Block("TurnRight", "TurnRight"), Block("Otro (3)", null) };

            string code = ProgramCompiler.ToCode(nodes);

            Assert.AreEqual("Program Main() {\n\tMove();\n\tTurnRight();\n\tOtro();\n}", code);
        }

        [Test]
        public void ToCode_EmptyProgram()
        {
            Assert.AreEqual("Program Main() {\n}", ProgramCompiler.ToCode(null));
        }

        // ------------------------------------------------------------ Repetir

        private static ProgramNode Loop(int count, params ProgramNode[] body) => ProgramNode.Loop("Repetir", count, body);

        [Test]
        public void Compile_Loop_RepeatsBodyThenContinues()
        {
            var nodes = new[]
            {
                Block("Move", "Move"),
                Loop(3, Block("TurnLeft", "TurnLeft"), Block("Move", "Move")),
                Block("TurnRight", "TurnRight"),
            };

            CollectionAssert.AreEqual(
                new[]
                {
                    TestAction.Move,
                    TestAction.TurnLeft, TestAction.Move,
                    TestAction.TurnLeft, TestAction.Move,
                    TestAction.TurnLeft, TestAction.Move,
                    TestAction.TurnRight,
                },
                ProgramCompiler.Compile<TestAction>(nodes));
        }

        [Test]
        public void Compile_NestedLoops()
        {
            var nodes = new[] { Loop(2, Block("Move", "Move"), Loop(2, Block("TurnLeft", "TurnLeft"))) };

            CollectionAssert.AreEqual(
                new[]
                {
                    TestAction.Move, TestAction.TurnLeft, TestAction.TurnLeft,
                    TestAction.Move, TestAction.TurnLeft, TestAction.TurnLeft,
                },
                ProgramCompiler.Compile<TestAction>(nodes));
        }

        [Test]
        public void Compile_LoopAsFirstBlock()
        {
            var nodes = new[] { Loop(2, Block("Move", "Move")), Block("TurnRight", "TurnRight") };

            CollectionAssert.AreEqual(
                new[] { TestAction.Move, TestAction.Move, TestAction.TurnRight },
                ProgramCompiler.Compile<TestAction>(nodes));
        }

        [Test]
        public void Compile_EmptyLoopAndCountOne()
        {
            var nodes = new[] { Loop(5), Loop(1, Block("Move", "Move")) };

            CollectionAssert.AreEqual(new[] { TestAction.Move }, ProgramCompiler.Compile<TestAction>(nodes));
        }

        [Test]
        public void Compile_UnknownInsideLoop_ReportedOnce()
        {
            var unknown = new List<string>();
            var nodes = new[] { Loop(3, Block("Decoracion", null), Block("Move", "Move")) };

            List<TestAction> actions = ProgramCompiler.Compile<TestAction>(nodes, n => unknown.Add(n.Name));

            Assert.AreEqual(3, actions.Count);
            CollectionAssert.AreEqual(new[] { "Decoracion" }, unknown);
        }

        [Test]
        public void TryCompile_TooManyActions_FailsWithoutActions()
        {
            // 10 × 10 × 3 = 300 acciones > 200
            var nodes = new[] { Loop(10, Loop(10, Block("Move", "Move"), Block("Move", "Move"), Block("TurnLeft", "TurnLeft"))) };

            bool ok = ProgramCompiler.TryCompile(nodes, out List<TestAction> actions, out string error);

            Assert.IsFalse(ok);
            Assert.IsEmpty(actions);
            StringAssert.Contains("300", error);
            Assert.AreEqual(300, ProgramCompiler.CountActions(nodes));
        }

        [Test]
        public void TryCompile_ExactlyAtLimit_Succeeds()
        {
            var nodes = new[] { Loop(10, Loop(10, Block("Move", "Move"), Block("Move", "Move"))) };

            bool ok = ProgramCompiler.TryCompile(nodes, out List<TestAction> actions, out _);

            Assert.IsTrue(ok);
            Assert.AreEqual(ProgramCompiler.MaxActions, actions.Count);
        }

        [Test]
        public void ToCode_LoopsAsIndentedFor()
        {
            var nodes = new[]
            {
                Block("Move", "Move"),
                Loop(3, Block("TurnLeft", "TurnLeft"), Loop(2, Block("Move", "Move"))),
            };

            Assert.AreEqual(
                "Program Main() {\n" +
                "\tMove();\n" +
                "\tfor (int i = 0; i < 3; i++) {\n" +
                "\t\tTurnLeft();\n" +
                "\t\tfor (int j = 0; j < 2; j++) {\n" +
                "\t\t\tMove();\n" +
                "\t\t}\n" +
                "\t}\n" +
                "}",
                ProgramCompiler.ToCode(nodes));
        }

        // ------------------------------------------------------------ traza de ejecución

        [Test]
        public void TryCompile_StepsMatchActionsAndLoopIterations()
        {
            ProgramNode move = Block("Move", "Move");
            ProgramNode left = Block("TurnLeft", "TurnLeft");
            ProgramNode inner = Loop(2, left);
            ProgramNode outer = Loop(2, move, inner);

            Assert.IsTrue(ProgramCompiler.TryCompile(new[] { outer }, out List<TestAction> actions,
                out List<ProgramStep> steps, out _));

            Assert.AreEqual(actions.Count, steps.Count);
            // Move, Left, Left, Move, Left, Left
            Assert.AreEqual(move, steps[0].Node);
            Assert.AreEqual(1, steps[0].Loops.Count);
            Assert.AreEqual(1, steps[0].Loops[0].Iteration);

            Assert.AreEqual(left, steps[2].Node);
            Assert.AreEqual(2, steps[2].Loops.Count);
            Assert.AreEqual(outer, steps[2].Loops[0].Loop);
            Assert.AreEqual(1, steps[2].Loops[0].Iteration);
            Assert.AreEqual(inner, steps[2].Loops[1].Loop);
            Assert.AreEqual(2, steps[2].Loops[1].Iteration);

            Assert.AreEqual(2, steps[3].Loops[0].Iteration); // segunda vuelta del Repetir externo
            Assert.AreEqual(2, steps[3].Loops[0].Count);
        }

        [Test]
        public void TryCompile_StepsOutsideLoopsHaveNoIterations()
        {
            Assert.IsTrue(ProgramCompiler.TryCompile(new[] { Block("Move", "Move") }, out List<TestAction> _,
                out List<ProgramStep> steps, out _));
            Assert.AreEqual(0, steps[0].Loops.Count);
        }

        [Test]
        public void ToCodeLines_MapsEachBlockToItsLine()
        {
            ProgramNode move = Block("Move", "Move");
            ProgramNode left = Block("TurnLeft", "TurnLeft");
            ProgramNode loop = Loop(3, left);

            List<string> lines = ProgramCompiler.ToCodeLines(new[] { move, loop }, out Dictionary<ProgramNode, int> lineOf);

            Assert.AreEqual("\tMove();", lines[lineOf[move]]);
            Assert.AreEqual("\tfor (int i = 0; i < 3; i++) {", lines[lineOf[loop]]);
            Assert.AreEqual("\t\tTurnLeft();", lines[lineOf[left]]);
            Assert.AreEqual(6, lines.Count); // Program, Move, for, TurnLeft, }, }
        }

        [Test]
        public void ToCode_TooManyActions_AddsWarning()
        {
            var nodes = new[] { Loop(10, Loop(10, Loop(3, Block("Move", "Move")))) };

            StringAssert.Contains("no se va a ejecutar", ProgramCompiler.ToCode(nodes));
        }
    }
}
