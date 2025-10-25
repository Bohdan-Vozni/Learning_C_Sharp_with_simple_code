using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Banchmark_with_parse;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace Banchmark
{
    [MemoryDiagnoser]
    [RankColumn]
    public class MyParserBenchmark
    {
        private const string STRING_TO_PARSE_WITH_ERROR = "JFJFJ22332";
        private const string STRING_TO_PARSE = "1233";

        private readonly MyParse _myParser = new MyParse();

        [Benchmark]
        public void TryCatchParseTestWithError()
        {
            int a = _myParser.TryCathParse(STRING_TO_PARSE_WITH_ERROR);
            int a1 = _myParser.TryCathParse(STRING_TO_PARSE_WITH_ERROR);
        }

        [Benchmark]
        public void TryParseTestWithError()
        {
            int a = _myParser.TryParse(STRING_TO_PARSE_WITH_ERROR);
        }

        [Benchmark]
        public void TryCatchParseTest()
        {
            int a = _myParser.TryCathParse(STRING_TO_PARSE);
        }

        [Benchmark]
        public void TryParseTest()
        {
            int a = _myParser.TryParse(STRING_TO_PARSE);
        }

    }
}
