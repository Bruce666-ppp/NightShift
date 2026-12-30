const params=new URLSearchParams(location.search);
const zh=(params.get('lang')||navigator.language).toLowerCase().startsWith('zh');
const t=(en,cn)=>zh?cn:en;
const $=id=>document.getElementById(id);
document.documentElement.lang=t('en','zh-CN');
if(zh){
 document.title='NightShift — 定时交给 AI，安心睡个好觉。';
 for(const e of document.querySelectorAll('[data-zh]'))e.textContent=e.dataset.zh;
 $('screen').src=$('screenLink').href='assets/nightshift-zh.png';
 $('screen').alt='NightShift 任务队列与编辑界面';
}
$('language').onclick=()=>{const next=new URL(location.href);next.searchParams.set('lang',t('zh','en'));location.href=next.href};
const cards=[
 ['M12 3a9 9 0 1 0 0 18a9 9 0 1 0 0-18M12 7v5l4 2','Down to the second','精确到秒','Edit all six date and time fields, jump ahead a few minutes or choose a custom time tomorrow.','手动编辑年月日和时分秒，也可以推迟几分钟，或设定明天的具体时间。'],
 ['M3 5h3v3H3zM10 6h11M3 12h3v3H3zM10 13h11M3 19h3M10 20h11','Independent tasks','独立任务','Give each prompt its own time, window and log. Duplicate a draft or cancel just one task.','每条提示词有自己的时间、窗口和记录。可以复制草稿，也能单独取消。'],
 ['M3 4h13v11H3zM16 9h5v11H8v-5M3 8h13','Multiple windows','多窗口调度','Stagger simultaneous tasks by 5–120 seconds. Each target is checked again before input.','同时到期的任务间隔 5 至 120 秒依次执行。每次输入前再次检查目标。'],
 ['M20 5v10H5m5-5-5 5 5 5','Enter is optional','按需回车','Start with paste only. Enable Enter per task after testing the target app’s shortcuts.','默认仅粘贴。在目标应用测试快捷键后，可为单个任务开启回车提交。'],
 ['M5 10h14v11H5zM8 10V7a4 4 0 0 1 8 0v3M12 14v3','Local by design','数据留在本机','No NightShift account, API key or analytics. Tasks are plain text on your PC. The target app handles the prompt.','无需注册或填写 API 密钥，无统计跟踪。任务明文存于本机，提示词由目标应用处理。'],
 ['M3 4h18v13H3zM8 21h8M12 17v4M14 7a4 4 0 0 0 4 5a4 4 0 1 1-4-5','Native Windows app','原生 Windows 应用','A lightweight dark desktop interface in English and Simplified Chinese, with a countdown to the next task.','轻量深色桌面界面，支持简体中文和英文，随时查看下一项任务的倒计时。']
];
for(const [path,en,cn,a,b] of cards){
 const card=document.createElement('article');
 card.innerHTML='<svg width="30" height="30" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6" aria-hidden="true"><path d="'+path+'"/></svg><h3>'+t(en,cn)+'</h3><p>'+t(a,b)+'</p>';
 $('cards').append(card);
}
for(const step of [
 t('Create a task and give it a name.','新建任务，填写任务名称。'),
 t('Write the prompt you want to use.','输入希望发送的提示词。'),
 t('Click Bind, then focus the empty input within 5 seconds.','点击绑定，5 秒内点击目标窗口的空白输入框。'),
 t('Choose a future local time and save.','设置本机未来时间并保存。'),
 t('Start the scheduler and confirm your windows.','启动调度，确认目标窗口和会话。'),
 t('Check the log and verify results in each app.','查看执行日志，在目标应用内核对结果。')
]){const li=document.createElement('li');li.textContent=step;$('steps').append(li)}
const faq=[
 ['What does NightShift do?','NightShift 能做什么？','It schedules local clipboard paste and optional Enter attempts in windows you bind. It cannot read an AI reply or confirm a submission succeeded.','它按计划在已绑定的窗口尝试粘贴和可选回车。它无法读取 AI 回复或确认提交成功。'],
 ['Can I use ChatGPT or Codex without an API key?','使用 ChatGPT 或 Codex 需要 API 密钥吗？','NightShift needs no API key. Sign in to the target app normally. Test a dedicated window that supports Ctrl+V and, if needed, Enter. A changed conversation inside the same window may go undetected.','NightShift 不需要密钥。请正常登录目标应用，用支持 Ctrl+V 和回车的独立窗口先测试。同一窗口内的会话切换可能无法检测。'],
 ['Will it work with my display off?','显示器关闭后还能执行吗？','The screen can be off while Windows stays awake and unlocked. Keyboard input may wake the display. NightShift requests system wakefulness only during active scheduling.','屏幕可以关闭，Windows 需保持唤醒和解锁。模拟按键可能点亮屏幕。仅在调度运行时请求系统保持唤醒。'],
 ['What if Windows locks or sleeps?','锁屏、睡眠或休眠会怎样？','Input needs an unlocked interactive desktop. Locking blocks it. Sleep and hibernation suspend scheduling. Shutdown ends it. Tasks more than five minutes late are skipped.','输入依赖未锁定的交互桌面。锁屏阻止输入，睡眠和休眠暂停运行，关机会结束程序。延误超过五分钟将跳过。'],
 ['Do limits and approval dialogs still apply?','配额限制和权限弹窗仍生效吗？','Yes. Your provider sets usage limits. A sign-in request or approval dialog can interrupt a task. NightShift grants no extra quota and cannot approve actions for you.','是的。用量由服务商控制。登录请求或权限弹窗可能中断任务。NightShift 不增加配额，也不会代为授权。'],
 ['Where are prompts stored?','提示词保存在哪里？','Tasks and logs are plain text in %LOCALAPPDATA%\\NightShift. Pasting replaces the clipboard. Other clipboard tools may retain a copy. Avoid secrets. Settings can clear finished tasks and all logs.','任务和日志明文保存在 %LOCALAPPDATA%\\NightShift。粘贴会覆盖剪贴板，其他剪贴板工具可能保留副本。请勿填写密钥。可在设置中清除已结束任务和全部日志。'],
 ['How do I stop a task?','如何取消任务？','Select a pending task and choose Cancel. Stop pauses the queue and prevents any remaining Enter step. It cannot retract input already sent. Check the app before rescheduling.','选中待执行任务并点击取消。停止会暂停队列并阻止尚未发出的回车，无法撤回已经输入的内容。重新安排前请核对目标应用。'],
 ['How do I uninstall?','如何卸载？','Exit NightShift and remove the app and shortcut. Setup installs to %LOCALAPPDATA%\\Programs\\NightShift. Keep your data folder for later or remove it separately after backup.','关闭程序并移除应用和快捷方式。安装目录为 %LOCALAPPDATA%\\Programs\\NightShift。数据目录可保留，或在备份后单独移除。']
];
for(const [en,cn,a,b] of faq){
 const item=document.createElement('details'),title=document.createElement('summary'),answer=document.createElement('p');
 title.textContent=t(en,cn);answer.textContent=t(a,b);item.append(title,answer);$('questions').append(item);
}
