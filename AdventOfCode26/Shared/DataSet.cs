namespace AdventOfCode26.Shared;

public closed class DataSet
{
    public static DataSet Test => new TestInput();
    public static DataSet Exercise => new ExerciseInput();
    
    public class TestInput : DataSet;
    public class ExerciseInput : DataSet;
}
