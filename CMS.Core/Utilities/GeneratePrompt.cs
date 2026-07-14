using CMS.Core.DTOs;

namespace CMS.Core.Utilities
{
    public class GeneratePrompt
    {
        public static string genPromptCodeMauCSharp(string deBai)
        {
            return $"Write a C# program (namespace is YourProgram, class is Program) with the following structure, including public static void Main() and public static ? yourFunction(). Also, write 5 Test cases according to the methods UT1, UT2, UT3, UT4, UT5 to check if the 'yourFunction' method works properly with the problem statement below. UT1, UT2, UT3, UT4, UT5 should return int (return 1 if 'yourFunction' passes the test and 0 if it fails). Use the Main method to print the test results in the format \"? - ? - ? - ? - ?\" without any additional output. The 'yourFunction' method must have the appropriate return type and parameters as specified in the problem statement below. Write the 'yourFunction' method inside the comment blocks //!!!!!!!!!!Start and //!!!!!!!!!!End (//!!!!!!!!!!Start\npublic static ? yourFunction(){{}}\n//!!!!!!!!!!End). The 'yourFunction' body must contain a comment: // TODO: Implement your logic here.\n- Immediately after the comment, include a 'return' statement with the default value of the return type (e.g., int: return 0, string: return \"\"). Here is the problem statement:\n{deBai}\nThank you!";
        }

        public static string genPromptCodeMauJavascript(string deBai)
        {
            return $"Write a Javascript program with the following structure,  including a main function and a function named 'yourFunction'. Also, write 5 Test cases according to the methods UT1, UT2, UT3, UT4, UT5 to check if the 'yourFunction' method works properly with the problem statement below. UT1, UT2, UT3, UT4, UT5 should return int (return 1 if 'yourFunction' passes the test and 0 if it fails). Use the main method to print the test results in the format \"? - ? - ? - ? - ?\" without any additional output. The 'yourFunction' method must have the appropriate return type and parameters as specified in the problem statement below. Write the 'yourFunction' method inside the comment blocks //!!!!!!!!!!Start and //!!!!!!!!!!End (//!!!!!!!!!!Start\nfunction yourFunction(){{}}\n//!!!!!!!!!!End). The 'yourFunction' body must contain a comment: // TODO: Implement your logic here.\n- Immediately after the comment, include a 'return' statement with the default value of the return type (e.g., int: return 0, string: return \"\"). Here is the problem statement:\n{deBai}\nThank you!";
        }

        public static string genPromptTestCase(string codeMoDau)
        {
            return $"Write 5 test cases (precede each test case with the character \"@\") to be used in the following code snippet:\n{codeMoDau}\nProvide input, output, and test case execution time (input should be a JSON-formatted object with property names enclosed in double quotes, output should be a single value, and test case execution time should be in seconds) for each test case. Use colons (:) after 'Input,' 'Output,' and 'Test case execution time' headings. Thank you!";
        }

        public static string genPromptDeBai()
        {
            return "Create an algorithm exam question with an extremely difficult level (Estimated completion time: 20 minutes) for a competitive exam. The question should require producing a result (No printing anything is allowed), and the provided input parameters should exclude any information entered from the keyboard (Requires writing 'yourFunction' method). The question must include #Introduction, #Problem Statement, #Suggestions, #Theory, #Instructions, #Input, and #Output sections (Each section should start with '#' followed by ':').Write in Vietnamese except #Introduction, #ProblemStatement, #Suggestions, #Theory, #Guidelines, #Input, and #Output. Thank you!";
        }

        public static string genPromptBaiTapTuongTu(SendMessageDTO sendMessageDTO)
        {
            return $"Design a programming challenge centered around '{sendMessageDTO.chiTietMonHoc.TenChiTietMonHoc}' concepts in the context of the '{sendMessageDTO.monHoc.TenMon}' course.\r\nNote: Clearly outline the specifications and requirements for the task, and ensure that no answers are provided.";
        }

        public static string genPromptKienThucLienQuan(SendMessageDTO sendMessageDTO)
        {
            return $"Outline the key concepts related to '{sendMessageDTO.chiTietMonHoc.TenChiTietMonHoc}' in the course '{sendMessageDTO.monHoc.TenMon}' to solve the following problem:\r\n```\r\n{sendMessageDTO.baiTap.DeBai}\r\n```\r\nNote: Only provide the relevant knowledge without giving a solution to the problem.";
        }

        public static string genPromptKiemTraLoi(SendMessageDTO sendMessageDTO)
        {
            return $"";
        }

        public static string genPromptDanhGiaLamBaiTap(string deBai)
        {
            return $"As an educator within an educational system, I've assigned the following task to my students:\r\n```{deBai}\r\n```\r\nBelow are the solutions submitted by the students\r\nI seek your assistance in evaluating the students' performance. Kindly respond in the specified format:\r\n```\r\nLogic: ?/10\r\n{{Comments}}\r\nAlgorithmic Thinking: ?/10\r\n{{Comments}}\r\nUser Interaction: ?/10\r\n{{Comments}}\r\nError Handling and Exceptions: ?/10\r\n{{Comments}}\r\nClarity and Simplicity: ?/10\r\n{{Comments}}\r\nRelative Performance: ?/10\r\n{{Comments}}\r\nSummary:\r\n{{Comments}}\r\n```\r\nImportant Notes:\r\n- Please indent your comments.\r\n- Providing at least one comment is mandatory.\r\n- Comments should focus on assessment and not include code edits.\r\n- If a certain criterion is not clearly expressed or a specific point cannot be determined, then take 10/10 and still give a comment.";
        }
    }
}

