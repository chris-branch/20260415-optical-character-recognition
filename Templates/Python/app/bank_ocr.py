class BankOcr:
    def parse_digit(self, block):
        """
        block: list of 3 strings, each 3 characters wide
        Returns: "0"-"9" for a recognized glyph, "?" for unrecognized
        """
        raise NotImplementedError

    def parse_account_number(self, lines):
        """
        lines: list of 4 strings (3 digit rows + 1 blank); each digit row is 27 chars wide
        Returns: 9-character string
        """
        raise NotImplementedError

    def validate_checksum(self, account_number):
        """
        account_number: 9-character string
        Returns: "valid" or "invalid"
        Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit
        """
        raise NotImplementedError

    def parse_account_number_with_status(self, lines):
        """
        lines: list of 4 strings (3 digit rows + 1 blank)
        Returns: account number string, optionally suffixed with " ERR", " ILL", or " AMB"
        Suffix priority: ILL > AMB > ERR
        """
        raise NotImplementedError
