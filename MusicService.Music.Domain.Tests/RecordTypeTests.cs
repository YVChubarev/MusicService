namespace MusicService.Music.Domain.Tests
{
    public class RecordTypeTests
    {
        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        [InlineData("a")]
        [InlineData("very-long-artist-type-name")]
        [InlineData("123")]
        [InlineData("a b c")]
        public void Ctor_ValidCode_SetsCode(string code)
        {
            RecordType recordType = new(code);

            Assert.Equal(code, recordType.Code);
        }

        [Theory]
        [InlineData("SOLO", "solo")]
        [InlineData("Band", "band")]
        [InlineData(" group ", "group")]
        [InlineData("\tDUO\n", "duo")]
        [InlineData("  OrChEsTrA  ", "orchestra")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            RecordType recordType = new(input);

            Assert.Equal(expected, recordType.Code);
        }

        [Fact]
        public void Ctor_Null_Unknown()
        {
            RecordType recordType = new(null);

            Assert.Equal(RecordType.Unknown, recordType);
        }

        [Fact]
        public void Equals_SameCode_True()
        {
            RecordType a = new("solo");
            RecordType b = new("solo");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            RecordType a = new("solo");
            RecordType b = new("band");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            RecordType a = new("SOLO");
            RecordType b = new("solo");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            RecordType a = new("solo");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_BoxedRecordType_True()
        {
            RecordType recordType = new("solo");
            object boxed = recordType;

            Assert.True(Equals(recordType, boxed));
            Assert.True(Equals(boxed, recordType));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            RecordType a = new("solo");

            Assert.False(Equals(a, null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            RecordType a = new("solo");

            Assert.False(Equals(a, a.Code));
            Assert.False(Equals(a, a.GetHashCode()));
        }

        [Theory]
        [InlineData("solo", "solo", true)]
        [InlineData("SOLO", "solo", true)]
        [InlineData("solo", "band", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            RecordType a = new(left);
            RecordType b = new(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            RecordType? a = null;
            RecordType? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            RecordType? a = null;
            RecordType b = new("solo");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            RecordType a = new("solo");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            RecordType a = new("solo");
            RecordType b = new("SOLO");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            RecordType a = new("solo");
            RecordType b = new("band");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            RecordType a = new("solo");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        public void ToString_ReturnsCode(string code)
        {
            RecordType recordType = new(code);

            Assert.Equal(code, recordType.ToString());
        }

        [Theory]
        [InlineData("SOLO")]
        [InlineData(" Solo ")]
        [InlineData("bAnD")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            RecordType recordType = new(input);

            Assert.Equal(recordType.Code, recordType.ToString());
            Assert.True(recordType.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            RecordType original = new("solo");
            RecordType reparsed = new(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
