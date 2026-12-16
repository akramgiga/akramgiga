import 'package:flutter_test/flutter_test.dart';

import 'package:alborsa_app/main.dart';

void main() {
  testWidgets('Alborsa dashboard renders core navigation', (WidgetTester tester) async {
    await tester.pumpWidget(const AlborsaApp());

    expect(find.text('الأسعار الآن'), findsOneWidget);
    expect(find.text('الدولار الأمريكي'), findsNWidgets(2));
    expect(find.text('المحوّل'), findsOneWidget);
  });
}
