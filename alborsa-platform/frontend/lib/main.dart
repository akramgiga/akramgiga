import 'package:flutter/material.dart';

void main() => runApp(const AlborsaApp());

class AlborsaApp extends StatelessWidget {
  const AlborsaApp({super.key});

  @override
  Widget build(BuildContext context) {
    const navy = Color(0xFF0F1E33);
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'البورصة',
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: navy, brightness: Brightness.light),
        scaffoldBackgroundColor: const Color(0xFFF5F7FA),
        fontFamily: 'Arial',
        useMaterial3: true,
      ),
      locale: const Locale('ar'),
      home: const DashboardPage(),
    );
  }
}

class DashboardPage extends StatelessWidget {
  const DashboardPage({super.key});

  static const quotes = [
    ('الدولار الأمريكي', '11.77', '+0.09%', true),
    ('اليورو', '12.61', '-0.16%', false),
    ('الجنيه الإسترليني', '14.75', '-0.54%', false),
    ('ذهب عيار 21', '1,378.3', '-1.06%', false),
  ];

  @override
  Widget build(BuildContext context) {
    return Directionality(
      textDirection: TextDirection.rtl,
      child: Scaffold(
        appBar: AppBar(
          backgroundColor: const Color(0xFF0F1E33),
          foregroundColor: Colors.white,
          title: const Text('البورصة', style: TextStyle(fontWeight: FontWeight.bold)),
          actions: [
            IconButton(onPressed: () {}, icon: const Icon(Icons.notifications_none)),
            IconButton(onPressed: () {}, icon: const Icon(Icons.person_outline)),
          ],
        ),
        body: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Text('الأسعار الآن', style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold)),
            const SizedBox(height: 6),
            Text('آخر تحديث: اليوم · 17:11 بتوقيت طرابلس', style: TextStyle(color: Colors.grey.shade600)),
            const SizedBox(height: 16),
            Card(
              elevation: 0,
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  const Text('الدولار الأمريكي', style: TextStyle(fontSize: 16, fontWeight: FontWeight.w600)),
                  const SizedBox(height: 8),
                  Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
                    const Text('11.77 د.ل', style: TextStyle(fontSize: 32, fontWeight: FontWeight.bold)),
                    Chip(label: const Text('+0.09%'), backgroundColor: Colors.green.shade50, labelStyle: TextStyle(color: Colors.green.shade800)),
                  ]),
                  const SizedBox(height: 20),
                  Container(height: 110, decoration: BoxDecoration(color: const Color(0xFFE8F1FA), borderRadius: BorderRadius.circular(12)), child: const Center(child: Text('الرسم البياني — سيتم ربطه ببيانات API'))),
                ]),
              ),
            ),
            const SizedBox(height: 16),
            ...quotes.map((q) => Card(
              elevation: 0,
              child: ListTile(
                leading: CircleAvatar(backgroundColor: q.$4 ? Colors.green.shade50 : Colors.red.shade50, child: Icon(Icons.trending_up, color: q.$4 ? Colors.green : Colors.red)),
                title: Text(q.$1, style: const TextStyle(fontWeight: FontWeight.w600)),
                subtitle: Text(q.$3, style: TextStyle(color: q.$4 ? Colors.green.shade700 : Colors.red.shade700)),
                trailing: Text('${q.$2} د.ل', style: const TextStyle(fontSize: 17, fontWeight: FontWeight.bold)),
              ),
            )),
          ],
        ),
        bottomNavigationBar: NavigationBar(destinations: const [
          NavigationDestination(icon: Icon(Icons.show_chart), label: 'الأسعار'),
          NavigationDestination(icon: Icon(Icons.swap_horiz), label: 'المحوّل'),
          NavigationDestination(icon: Icon(Icons.pie_chart_outline), label: 'ممتلكاتي'),
          NavigationDestination(icon: Icon(Icons.menu), label: 'المزيد'),
        ]),
      ),
    );
  }
}
