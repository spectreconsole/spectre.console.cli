namespace Spectre.Console.Tests.Unit.Cli;

public sealed partial class CommandAppTests
{
    [ExpectationPath("Parsing")]
    public sealed class Parsing
    {
        [ExpectationPath("UnknownCommand")]
        public sealed class UnknownCommand
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_When_Command_Is_Unknown()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("cat", "14");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Unknown_Command_When_Current_Command_Has_No_Arguments()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<EmptyCommand>("empty");
                });

                // When
                var result = app.Run("empty", "other");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_3")]
            public Task Should_Return_Correct_Text_With_Suggestion_When_Command_Followed_By_Argument_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.AddBranch<CommandSettings>("dog", a =>
                    {
                        a.AddCommand<CatCommand>("cat");
                    });
                });

                // When
                var result = app.Run("dog", "bat", "14");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_4")]
            public Task Should_Return_Correct_Text_With_Suggestion_When_Root_Command_Followed_By_Argument_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.AddCommand<CatCommand>("cat");
                });

                // When
                var result = app.Run("bat", "14");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_5")]
            public Task Should_Return_Correct_Text_With_Suggestion_And_No_Arguments_When_Root_Command_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.SetDefaultCommand<GenericCommand<EmptyCommandSettings>>();
                app.Configure(config =>
                {
                    config.AddCommand<GenericCommand<EmptyCommandSettings>>("cat");
                });

                // When
                var result = app.Run("bat");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_6")]
            public Task Should_Return_Correct_Text_With_Suggestion_And_No_Arguments_When_Command_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.SetDefaultCommand<GenericCommand<EmptyCommandSettings>>();
                app.Configure(configurator =>
                {
                    configurator.AddBranch<CommandSettings>("dog", a =>
                    {
                        a.AddCommand<CatCommand>("cat");
                    });
                });

                // When
                var result = app.Run("dog", "bat");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_7")]
            public Task Should_Return_Correct_Text_With_Suggestion_When_Root_Command_After_Argument_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.SetDefaultCommand<GenericCommand<FooCommandSettings>>();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<GenericCommand<BarCommandSettings>>("bar");
                });

                // When
                var result = app.Run("qux", "bat");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_8")]
            public Task Should_Return_Correct_Text_With_Suggestion_When_Command_After_Argument_Is_Unknown_And_Distance_Is_Small()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddBranch<FooCommandSettings>("foo", a =>
                    {
                        a.AddCommand<GenericCommand<BarCommandSettings>>("bar");
                    });
                });

                // When
                var result = app.Run("foo", "qux", "bat");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("CannotAssignValueToFlag")]
        public sealed class CannotAssignValueToFlag
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_For_Long_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "--alive=indeterminate", "foo");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Short_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "-a=indeterminate", "foo");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("NoValueForOption")]
        public sealed class NoValueForOption
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_For_Long_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "--name");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Short_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "-n");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("NoMatchingArgument")]
        public sealed class NoMatchingArgument
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<GiraffeCommand>("giraffe");
                });

                // When
                var result = app.Run("giraffe", "foo", "bar", "baz");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("UnexpectedOption")]
        public sealed class UnexpectedOption
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_For_Long_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("--foo");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Short_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("-f");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("UnknownOption")]
        public sealed class UnknownOption
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_For_Long_Option_If_Strict_Mode_Is_Enabled()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.UseStrictParsing();
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "--unknown");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Short_Option_If_Strict_Mode_Is_Enabled()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.UseStrictParsing();
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "-u");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("OptionWithoutName")]
        public sealed class OptionWithoutName
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text_For_Short_Option()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", "-", " ");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_2")]
            public Task Should_Return_Correct_Text_For_Missing_Long_Option_Value_With_Equality_Separator()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"--foo=");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_3")]
            public Task Should_Return_Correct_Text_For_Missing_Long_Option_Value_With_Colon_Separator()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"--foo:");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_4")]
            public Task Should_Return_Correct_Text_For_Missing_Short_Option_Value_With_Equality_Separator()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"-f=");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Fact]
            [Expectation("Test_5")]
            public Task Should_Return_Correct_Text_For_Missing_Short_Option_Value_With_Colon_Separator()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"-f:");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("InvalidShortOptionName")]
        public sealed class InvalidShortOptionName
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"-f0o");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("LongOptionNameIsOneCharacter")]
        public sealed class LongOptionNameIsOneCharacter
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"--f");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("LongOptionNameIsMissing")]
        public sealed class LongOptionNameIsMissing
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"-- ");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("LongOptionNameStartWithDigit")]
        public sealed class LongOptionNameStartWithDigit
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"--1foo");

                // Then
                return Verifier.Verify(result.Output);
            }
        }

        [ExpectationPath("LongOptionNameContainSymbol")]
        public sealed class LongOptionNameContainSymbol
        {
            [Fact]
            [Expectation("Test_1")]
            public Task Should_Return_Correct_Text()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", $"--f€oo");

                // Then
                return Verifier.Verify(result.Output);
            }

            [Theory]
            [InlineData("--f-oo")]
            [InlineData("--f-o-o")]
            [InlineData("--f_oo")]
            [InlineData("--f_o_o")]
            public void Should_Allow_Special_Symbols_In_Name(string option)
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(configurator =>
                {
                    configurator.AddCommand<DogCommand>("dog");
                });

                // When
                var result = app.Run("dog", option);

                // Then
                result.Output.ShouldBe("Error: Command 'dog' is missing required argument 'AGE'.");
            }
        }

        /// <summary>
        /// -v or --version switches should result in the Version option being set
        /// on VersionSettings, and then VersionCommand.Execute(...) being called
        /// </summary>
        [Theory]
        [InlineData("-v")]
        [InlineData("--version")]
        public void Should_Run_Custom_Version_Command(string versionOption)
        {
            // Given
            var app = new CommandAppTester();
            app.Configure(configurator =>
            {
                configurator.AddCommand<Spectre.Console.Tests.Data.VersionCommand>("CustomVersionCommand");
            });

            // When
            var result = app.Run("CustomVersionCommand", versionOption, "1.2.5");

            // Then
            result.Output.ShouldBe("VersionCommand ran, Version: 1.2.5");
        }

        public sealed class StrictParsingMissingOptionValue
        {
            private sealed class OptionalNameSettings : CommandSettings
            {
                [CommandOption("--first")]
                [DefaultValue("<first>")]
                public string First { get; set; } = string.Empty;

                [CommandOption("--last")]
                [DefaultValue("<last>")]
                public string Last { get; set; } = string.Empty;
            }

            private sealed class RequiredNameSettings : CommandSettings
            {
                [CommandOption("--first", isRequired: true)]
                [DefaultValue("<first>")]
                public string First { get; set; } = string.Empty;

                [CommandOption("--last", isRequired: true)]
                [DefaultValue("<last>")]
                public string Last { get; set; } = string.Empty;
            }

            private class BranchWithDefaultSettings : CommandSettings
            {
                [CommandOption("--branch-opt")]
                public string BranchOpt { get; set; } = string.Empty;
            }

            private sealed class DefaultChildSettings : BranchWithDefaultSettings
            {
                [CommandOption("--child-opt")]
                public string ChildOpt { get; set; } = string.Empty;
            }

            [Theory]
            [InlineData("first", new[] { "testcmd", "--first" })]
            [InlineData("last", new[] { "testcmd", "--last" })]
            [InlineData("first", new[] { "testcmd", "--first", "--last", "doe" })]
            [InlineData("last", new[] { "testcmd", "--first", "john", "--last" })]
            [InlineData("first", new[] { "testcmd", "--last", "doe", "--first" })]
            public void Should_Report_Missing_Value_For_Optional_String_Options_In_Strict_Mode(string optionName, string[] args)
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.Settings.StrictParsing = true;
                    config.PropagateExceptions();
                    config.AddCommand<GenericCommand<OptionalNameSettings>>("testcmd");
                });

                // When
                var exception = Record.Exception(() => app.Run(args));

                // Then
                exception.ShouldBeOfType<CommandParseException>().And(ex =>
                {
                    ex.Message.ShouldBe($"Option '{optionName}' is defined but no value has been provided.");
                });
            }

            [Theory]
            [InlineData("first", new[] { "testcmd", "--first", "--last", "doe" })]
            [InlineData("last", new[] { "testcmd", "--first", "john", "--last" })]
            [InlineData("first", new[] { "testcmd", "--last", "doe", "--first" })]
            public void Should_Report_Missing_Value_For_Required_String_Options_In_Strict_Mode(string optionName, string[] args)
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.Settings.StrictParsing = true;
                    config.PropagateExceptions();
                    config.AddCommand<GenericCommand<RequiredNameSettings>>("testcmd");
                });

                // When
                var exception = Record.Exception(() => app.Run(args));

                // Then
                exception.ShouldBeOfType<CommandParseException>().And(ex =>
                {
                    ex.Message.ShouldBe($"Option '{optionName}' is defined but no value has been provided.");
                });
            }

            [Theory]
            [InlineData("first", new[] { "--first" })]
            [InlineData("first", new[] { "--first", "--last", "doe" })]
            public void Should_Report_Missing_Value_For_Root_Default_Command_In_Strict_Mode(string optionName, string[] args)
            {
                // Given
                var app = new CommandAppTester();
                app.SetDefaultCommand<GenericCommand<OptionalNameSettings>>();
                app.Configure(config =>
                {
                    config.Settings.StrictParsing = true;
                    config.PropagateExceptions();
                });

                // When
                var exception = Record.Exception(() => app.Run(args));

                // Then
                exception.ShouldBeOfType<CommandParseException>().And(ex =>
                {
                    ex.Message.ShouldBe($"Option '{optionName}' is defined but no value has been provided.");
                });
            }

            [Fact]
            public void Should_Report_Missing_Value_For_Branch_Option_With_Default_Command_In_Strict_Mode()
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.Settings.StrictParsing = true;
                    config.PropagateExceptions();
                    config.AddBranch<BranchWithDefaultSettings>("branch", branch =>
                    {
                        branch.SetDefaultCommand<GenericCommand<DefaultChildSettings>>();
                    });
                });

                // When
                var exception = Record.Exception(() => app.Run("branch", "--branch-opt"));

                // Then
                exception.ShouldBeOfType<CommandParseException>().And(ex =>
                {
                    ex.Message.ShouldBe("Option 'branch-opt' is defined but no value has been provided.");
                });
            }

            [Theory]
            [InlineData(new[] { "animal", "4", "-a", "false", "--name", "Kitty", "--agility", "four" }, false)]
            [InlineData(new[] { "animal", "4", "--name=Kitty", "--agility", "four" }, false)]
            public void Should_Parse_Valid_Branch_And_Default_Command_Options_In_Strict_Mode(string[] args, bool expectedIsAlive)
            {
                // Given
                var app = new CommandAppTester();
                app.Configure(config =>
                {
                    config.Settings.StrictParsing = true;
                    config.PropagateExceptions();
                    config.AddBranch<AnimalSettings>("animal", animal =>
                    {
                        animal.SetDefaultCommand<CatCommand>();
                    });
                });

                // When
                var result = app.Run(args);

                // Then
                result.ExitCode.ShouldBe(0);
                result.Settings.ShouldBeOfType<CatSettings>().And(cat =>
                {
                    cat.Legs.ShouldBe(4);
                    cat.IsAlive.ShouldBe(expectedIsAlive);
                    cat.Name.ShouldBe("Kitty");
                    cat.Agility.ShouldBe(4);
                });
            }
        }
    }
}