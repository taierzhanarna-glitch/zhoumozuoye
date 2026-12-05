// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const languageCookieName = "site-language";

const kazakhToChinese = {
    "Әмбебап басқару жүйесі": "通用管理系统",
    "Студенттерді басқару": "学生管理",
    "Студенттер": "学生管理",
    "Деректерді талдау": "数据分析",
    "Пайдаланушы орталығы": "用户中心",
    "Кіру": "登录",
    "Шығу": "退出",
    "Басты бет": "首页",
    "Студенттер тізімі": "学生列表",
    "Студент қосу": "新增学生",
    "Студент профилі": "学生资料",
    "Аты-жөні": "姓名",
    "Аты, тегі немесе мамандығы бойынша іздеу": "请输入姓名、姓氏或专业",
    "Іздеу": "查询",
    "Тазалау": "重置",
    "Аватар": "头像",
    "Аты": "名字",
    "Тегі": "姓氏",
    "Мамандығы": "专业",
    "Күйі": "状态",
    "Әрекет": "操作",
    "Белсенді": "正常",
    "Профильді көру": "查看资料",
    "Сәйкес студент табылмады": "没有找到符合条件的学生",
    "Атын енгізіңіз": "请输入名字",
    "Тегін енгізіңіз": "请输入姓氏",
    "Мамандығын енгізіңіз": "请输入专业",
    "Тек JPG, JPEG және PNG файлдары, ең үлкен өлшемі — 2 МБ.": "仅支持 JPG、JPEG、PNG，最大 2 MB。",
    "Сақтау": "保存",
    "Бас тарту": "取消",
    "Студенттер тізіміне оралу": "返回学生列表",
    "Аватар сәтті жүктелді": "头像上传成功",
    "Аватар жүктелмеген": "暂未上传头像",
    "Студент туралы толық ақпарат": "查看学生详细信息",
    "Әкімші ретінде кіру": "管理员登录",
    "Студенттерді басқару және деректерді талдау үшін кіріңіз": "登录后使用学生管理和数据分析功能",
    "Пайдаланушы атын енгізіңіз": "请输入用户名",
    "Құпиясөзді енгізіңіз": "请输入密码",
    "Әкімші тіркелгіңіз жоқ па?": "还没有管理员账号？",
    "Тіркелу": "立即注册",
    "Әкімші тіркелгісін жасау": "注册管理员账号",
    "Тіркелгеннен кейін басқару жүйесін пайдалана аласыз": "注册后即可使用学生管理和数据分析功能",
    "3–50 таңба енгізіңіз": "请输入 3-50 位用户名",
    "Көрсетілетін атты енгізіңіз": "请输入显示名称",
    "Кемінде 8 таңба": "至少 8 个字符",
    "Құпиясөзді қайта енгізіңіз": "再次输入密码",
    "Тіркелгі жасау": "注册账号",
    "Тіркелгіңіз бар ма?": "已有账号？",
    "Кіру бетіне оралу": "返回登录",
    "Студенттер туралы жалпы мәлімет": "学生数据概览",
    "Студенттер саны": "学生总数",
    "Мамандықтар саны": "专业数量",
    "Аватары бар": "已有头像",
    "Аватары жоқ": "未上传头像",
    "Мамандықтар бойынша бөліну": "专业分布",
    "Студенттер туралы дерек жоқ.": "暂无学生数据。",
    "Соңғы қосылған студенттер": "最近添加的学生",
    "Әкімшінің жеке деректерін басқару": "管理管理员个人资料",
    "Деректерді сақтау": "保存资料",
    "Құпиясөзді өзгерту": "修改密码",
    "Әріптер, сандар және таңбалардан тұратын құпиясөз қолданыңыз": "建议使用包含大小写字母、数字和符号的密码",
    "Ағымдағы құпиясөз": "当前密码",
    "Жаңа құпиясөз": "新密码",
    "Жаңа құпиясөзді растау": "确认新密码",
    "Өзгерісті растау": "确认修改",
    "Артқа": "返回",
    "Әдепкі тіркелгі": "默认账号",
    "Құпиясөз": "密码",
    "Жүйе әкімшісі": "系统管理员",
    "Сурет өлшемі 2 МБ-тан аспауы керек.": "图片大小不能超过 2 MB。",
    "Бос файлды жүктеу мүмкін емес.": "不能上传空文件。",
    "Тек JPG, JPEG немесе PNG суреттерін жүктеуге болады.": "只允许上传 JPG、JPEG 或 PNG 图片。",
    "Файл түрі JPEG немесе PNG болуы керек.": "文件内容类型必须是 JPEG 或 PNG。",
    "Файлдың мазмұны жарамды JPEG немесе PNG суреті емес.": "文件内容不是有效的 JPEG 或 PNG 图片。",
    "Атыңызды енгізіңіз.": "请输入名字。",
    "Тегіңізді енгізіңіз.": "请输入姓氏。",
    "Мамандығыңызды енгізіңіз.": "请输入专业。",
    "Пайдаланушы аты немесе құпиясөз дұрыс емес.": "用户名或密码不正确。",
    "Бұл пайдаланушы аты бұрыннан бар. Басқа атау таңдаңыз.": "该用户名已经存在，请换一个用户名。",
    "Сурет өлшемі 2 МБ-тан аспауы керек.": "图片大小不能超过 2 MB。",
    "Тек JPG, JPEG немесе PNG суреттерін жүктеуге болады.": "只允许上传 JPG、JPEG 或 PNG 图片。",
    "Барлығы:": "共："
};

function translateToChinese() {
    const translations = Object.entries(kazakhToChinese).sort((left, right) => right[0].length - left[0].length);
    const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
    const textNodes = [];
    while (walker.nextNode()) {
        if (!walker.currentNode.parentElement.closest("script,style")) {
            textNodes.push(walker.currentNode);
        }
    }

    for (const node of textNodes) {
        let value = node.nodeValue;
        for (const [kazakh, chinese] of translations) {
            value = value.split(kazakh).join(chinese);
        }
        node.nodeValue = value;
    }

    for (const element of document.querySelectorAll("input[placeholder]")) {
        for (const [kazakh, chinese] of translations) {
            element.placeholder = element.placeholder.split(kazakh).join(chinese);
        }
    }
    for (const [kazakh, chinese] of translations) {
        document.title = document.title.split(kazakh).join(chinese);
    }
    document.documentElement.lang = "zh-CN";
}

function applyLanguage() {
    const cookie = document.cookie.split("; ").find(item => item.startsWith(`${languageCookieName}=`));
    const language = cookie ? decodeURIComponent(cookie.split("=")[1]) : "kk";
    if (language === "zh") {
        translateToChinese();
    }
}

document.addEventListener("DOMContentLoaded", applyLanguage);
