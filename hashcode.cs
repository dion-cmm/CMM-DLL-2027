using System;
using System.Security.Cryptography;
using System.Text;

namespace CMM
{
	public class Hashcode
	{
        //****************************************************************************************************************
        //This is my own mini-decoder/encoder routine.
		//This will call a function that will bring in a number and 
		//create a HASH Code which consists of 12 characters in front
		//and 12 characters behind the code (all 24 codes mean nothing).
		//it will then take the ID number (regardless of the number of digits)
		//and convert them to lower case letters based on the ascii chart
		//Obviously the decoder, parses all the information and returns the value
		//of the original ID
		//Nothing fancy, but effective....i think
		//DJR - 7.26.06
        //****************************************************************************************************************
		
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public static string EncodeValue(long value, int ranCounter = 1)
		{
			//This function will bring in a NUMERIC Variable and return a HASH Code
			//associated with that variable
			//DJR - 7.26.06
			///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
		
			//Setup variables to use
			int counter = 0;
			string frontHash = "";
			string backHash = "";
			string completHashCode = "";
			string encodeValue = "";
			int newSeed = 0;
			
			//simply loop through 12 times and add a new code to the
			//front HASH code
			for (counter = 1; counter <= 12; counter++) 
			{
                newSeed = (counter * ranCounter);
                frontHash += Functions.RandomAsciiValue(newSeed);
			}


            for (counter = 1; counter <= 12; counter++)
            {
                newSeed = (counter * (ranCounter * 3));
                backHash += Functions.RandomAsciiValue(newSeed);
            }

				
			//call a function that will take the VALUE variable passed into this function
			//and return the ASCII value of that
			encodeValue = EncodeNumber(value);
		
			//piece together the complete HASH Code
			completHashCode = frontHash + encodeValue + backHash;
		
			//return the HASH Code
			return completHashCode;
		}
		public static string EncodeValueSecondValue(long value, string firstCode)
		{
		
			string secondCode = EncodeValue(value,2);
		
			while (firstCode == secondCode)
			{
				secondCode = EncodeValue(value,2);
			}
		
			return secondCode;
		
		}
		public static string EncodeNumber(long encodeValue)
		{
			// This function will bring in the ACTUAL Value(number) that needs to 
			// be encoded. It will loop through each number (the length of the number)
			// and generate a corresponding letter between a-j (10th letter of alphabet)
			// since we can only have a number between 0-9
			// DJR - 7.26.06
			///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
		
			int counter = 0;
			string encodedString = "";
			int tempNumber = 0;
			string encodedValueString = Functions.cmm_cstr(encodeValue);
			string tempString = "";
		
			//loop through the number of characters in the value
			for (counter = 0; counter < encodedValueString.Length; counter++) 
			{
				tempString = encodedValueString.Substring(counter, 1);
			
				//get the number's one at a time
				tempNumber = Functions.cmm_cint(tempString);
		
				//for the current number + 97 to put it within the ASCII chart for the
				//letters (a-z)
				tempNumber += 97;
		
				//Take the new number and return the character value and add it to the CodedValue
				encodedString += Convert.ToChar(tempNumber);
			}
		
			//Return the Encoded Value
			return encodedString;
		
		}
		public static long DecodeNumber(string decodeString)
		{
			// This function will bring in HASHCODE of the VALUE we actually need
			// and convert it to the number for processing
			// DJR - 7.26.06
			///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
		
			string decodedValue = "";
			int counter = 0;
			string tempCode = "";
			int convertedCode = 0;
			long convertedBack = 0;
			
			//loop through all the characters of the HASH String	
			for (counter = 0; counter < decodeString.Length; counter++) 
			{
				//get the codes 1 by 1
				tempCode = decodeString.Substring(counter, 1);
				
				char tempChar = Convert.ToChar(tempCode);
						
				//this will take the character, and return the ASCII numeric value
				convertedCode = (int)Convert.ToChar(tempChar);
		
				//we then need to subtract 97 (because we added when build the HASH), to
				//get the actual number we want
				convertedBack = Functions.cmm_clng(convertedCode) - 97;
		
				//take the number and add it to the continous string, to build the
				//complete UN-HASHED Value (which should be the original value)
				decodedValue+= convertedBack;
			}
		
			//Convert the value to a Numeric value, and return the value
			return Functions.cmm_clng(decodedValue);
		
		}
		public static long DecodeValue(string encodedValue)
		{
			// This function will bring in the HASH Code and it will
			// return ONLY the original value that was ENCODED.
			// DJR - 7.26.06
			///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
		
			string leftString = "";
			string codeValue = "";
			long decodedValue = 0;
		
			if (encodedValue.Length > 24) 
			{
				
				//We first want to remove the right 12 characters from the
				//HASH Code
				leftString = Functions.cmm_left(encodedValue, encodedValue.Length - 12);
		
				//We now remove the LEFT 12 characters, leaving us with a string
				//of X characters that still needs to be decoded into a number
				codeValue = Functions.cmm_right(leftString, leftString.Length - 12);
		
				//We now call a function and send it the CODED Value and decode the
				//STRING and return it back to a number
				decodedValue = DecodeNumber(codeValue);
			}
				
			//Return the Number that we Decoded
			return Functions.cmm_clng(decodedValue);

        }

        #endregion


        //****************************************************************************************************************
        //                                                  HMAC-Sha1
        //****************************************************************************************************************
        public static string GetSHA1(string keyValue, string secretKeyValue)
        {
            string returnValue = "";

            // Your secret key (e.g., API key)
            byte[] key = Encoding.UTF8.GetBytes(secretKeyValue);

            // Data to sign (e.g., request parameters and timestamp)
            byte[] dataBytes = Encoding.UTF8.GetBytes(keyValue);

            using (var hmac = new HMACSHA1(key))
            {
                byte[] hash = hmac.ComputeHash(dataBytes);
                returnValue = BitConverter.ToString(hash).Replace("-", "").ToLower();
            }

            return returnValue;
        }
        public static string GetSHA256(string keyValue, string secretKeyValue)
        {
            string returnValue = "";

            // Your secret key (e.g., API key)
            byte[] key = Encoding.UTF8.GetBytes(secretKeyValue);

            // Data to sign (e.g., request parameters and timestamp)
            byte[] dataBytes = Encoding.UTF8.GetBytes(keyValue);

            using (var hmac = new  HMACSHA256(key))
            {
                byte[] hash = hmac.ComputeHash(dataBytes);
                returnValue = BitConverter.ToString(hash).Replace("-", "").ToLower();
            }

            return returnValue;
        }
    } //class Hashcode
}	//namespcae CMM