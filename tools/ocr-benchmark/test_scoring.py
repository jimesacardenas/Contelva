import unittest

from scoring import amount, day, score


class ScoringTests(unittest.TestCase):
    def test_amounts_are_compared_by_value(self):
        for printed in ("1.284,50 €", "1284.50", "1284,5", "1.284,50 EUR", 1284.5):
            self.assertEqual(amount(printed), amount("1284.50"), printed)

    def test_withholding_sign_is_ignored(self):
        self.assertEqual(amount("-360,00 €"), amount("360"))

    def test_percentages_are_amounts(self):
        self.assertEqual(amount("21 %"), amount("21"))

    def test_dates_are_compared_by_value(self):
        for printed in ("2027-04-01", "01/04/2027", "1 de abril de 2027", "01-04-2027 08:17"):
            self.assertEqual(day(printed), "2027-04-01", printed)

    def test_text_ignores_case_and_spaces(self):
        result = score({"supplier": "Casa Ñu, S.L."}, {"supplier": " CASA  ÑU, S.L."})
        self.assertEqual(result, {"supplier": "ok"})

    def test_an_absent_field_must_be_empty(self):
        for empty in (None, "", "null"):
            self.assertEqual(score({"date": None}, {"date": empty}), {"date": "ok"})
        self.assertEqual(score({"date": None}, {}), {"date": "ok"})

    def test_a_value_for_an_absent_field_is_invented(self):
        self.assertEqual(score({"date": None}, {"date": "01/01/2027"}), {"date": "invented"})
        self.assertEqual(score({"withholding": None}, {"withholding": "0"}), {"withholding": "invented"})

    def test_a_misread_or_missing_visible_field_is_wrong(self):
        self.assertEqual(score({"total": 30.0}, {"total": "80,00"}), {"total": "wrong"})
        self.assertEqual(score({"total": 30.0}, {"total": None}), {"total": "wrong"})
        self.assertEqual(score({"date": "2027-04-01"}, {"date": "abril"}), {"date": "wrong"})


if __name__ == "__main__":
    unittest.main()
