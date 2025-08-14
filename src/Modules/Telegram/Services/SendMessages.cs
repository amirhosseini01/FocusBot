using FocusBot.Modules.Telegram.Common;
using FocusBot.Modules.Telegram.Dto;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace FocusBot.Modules.Telegram.Services;

public static class SendMessages
{
    public static async Task SendStartMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                                    جهت شرکت در قرعه کشی ✨ روی دکمه زیر کلیک کنید
                                    """,
            replyMarkup: new InlineKeyboardButton[] { TelegramMessages.RegisterLottery }, cancellationToken: ct);
    }

    public static async Task SendConfirmVoiceMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    ✅ صدای شما با موفقیت دریافت شد منتظر تایید شماست.
                                    
                                    
                                    
                                    🎯 در صورتی که از انتشار پیام خود راضی هستید گزینه تایید انتشار را بزنید. اگر هنوز برنده نشده اید در صورت تایید انتشار مجددا هم میتوانید صدای جدیدی بفرستید.
                                    
                                    
                                    📢 همواره **آخرین پیام صوتی تایید شده شما** در صورت برنده شدن، به‌صورت **اتوماتیک** در کانال Focus منتشر خواهد شد.
                                    ---
                                    
                                    ⛔️⛔️ در صورتی که دکمه تایید را نزنید پیامتان منتشر نخواهد شد.
                                    
                                    
                                    📡 آدرس کانال اصلی Focus:  
                                    @focuschanneltest
                                    
                                    🗂️ آدرس کانال آرشیو:  
                                    @focusarchivetest
                                    """,
            replyMarkup: new InlineKeyboardButton[] { TelegramMessages.ConfirmVoice }, cancellationToken: ct);
    }
    
    public static async Task SendPreConfirmVoiceMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                                  ✅ صدای شما با موفقیت دریافت شد منتظر تایید شماست.
                                    
                                    
                                    
                                    🎯 در صورتی که از انتشار پیام خود راضی هستید گزینه تایید انتشار را بزنید. اگر هنوز برنده نشده اید در صورت تایید انتشار مجددا هم میتوانید صدای جدیدی بفرستید.
                                    
                                    
                                    📢 همواره **آخرین پیام صوتی تایید شده شما** در صورت برنده شدن، به‌صورت **اتوماتیک** در کانال Focus منتشر خواهد شد.
                                    ---
                                    
                                    ⛔️⛔️ در صورتی که دکمه تایید را نزنید پیامتان منتشر نخواهد شد.
                                    
                                    
                                    📡 آدرس کانال اصلی Focus:  
                                    @focuschanneltest
                                    
                                    🗂️ آدرس کانال آرشیو:  
                                    @focusarchivetest
                                    """,
            replyMarkup: new InlineKeyboardButton[] { TelegramMessages.PreConfirmVoice }, cancellationToken: ct);
    }

    public static async Task SendSuccessCancelMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    
                                                    انصراف شما با موفقیت انجام شد ✅
                                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest

                                    """,
            replyMarkup: new InlineKeyboardButton[] { TelegramMessages.RegisterLottery }, cancellationToken: ct);
    }

    public static async Task SendCancelOptionsMessage(ITelegramBotClient bot, Chat chat, ReplyMarkup? replyMarkup, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                        آیا از انصراف اطمینان داری؟ 😭😱
                                    """,
            replyMarkup: replyMarkup,
            cancellationToken: ct);
    }

    public static async Task VoiceSavedSuccessFully(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    وویس شما، با موفقیت ذخیره گردید ✅
                                     بعد از برنده شدن منتشر خواهد شد 🥇
                                    در صورت ارسال مجدد وویس  فایل جدید با قبلی جایگزین خواهد شد 🙄

                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest
                                    """,
            cancellationToken: ct);
    }

    public static async Task VoiceReplacedSuccessFully(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    وویس جدید با فایل قبلی جایگزین گردید ✅

                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest

                                    """,
            cancellationToken: ct);
    }

    public static async Task SendAlreadyRegisteredMessage(ITelegramBotClient bot, Chat chat, LotterySummaryDto lotterySummary, CancellationToken ct = default)
    {
        if (lotterySummary.IsCurrentUserWinner)
        {
            await bot.SendMessage(chat, """
                                        
                                                        شما برنده هستید! 🥇
                                                        وویس خود را ارسال نمایید✅
                                                         
                                                         کانال اصلی:
                                        @focuschanneltest

                                        کانال آرشیو:
                                        @focusarchivetest
                                        
                                                    
                                        """, replyMarkup: new InlineKeyboardButton[] { TelegramMessages.ConfirmVoice }, cancellationToken: ct);
        }
        else if (lotterySummary.CurrentUserLottery?.LotteryDate is null)
        {
            await SendWaitForDoingLotteryMessage(bot: bot, chat: chat, lotterySummary: lotterySummary, ct: ct);
        }
        else
        {
            await bot.SendMessage(chat, """
                                        
                                                        شما قبلا در قرعه کشی شرکت کرده اید! ✅
                                                        کمی منتظر بمانید 🥱
                                                         مطلع خواهید شد 😎🥇
                                                         
                                                         کانال اصلی:
                                        @focuschanneltest

                                        کانال آرشیو:
                                        @focusarchivetest
                                        
                                                    
                                        """, cancellationToken: ct);
        }
    }
    
    public static async Task SendWaitForDoingLotteryMessage(ITelegramBotClient bot, Chat chat, LotterySummaryDto lotterySummary, CancellationToken ct = default)
    {
        if (lotterySummary.IsCurrentUserWinner)
        {
            await bot.SendMessage(chat, """
                                        
                                                        شما برنده هستید! 🥇
                                                        وویس خود را ارسال نمایید✅
                                                         
                                                         کانال اصلی:
                                        @focuschanneltest

                                        کانال آرشیو:
                                        @focusarchivetest
                                        
                                                    
                                        """, replyMarkup: new InlineKeyboardButton[] { TelegramMessages.ConfirmVoice }, cancellationToken: ct);
        }
        else
        {
            await bot.SendMessage(chat, $"""
                                        شما با موفقیت در قرعه کشی شرکت داده شده اید.
                                        ربات بزودی شما را از وضعیت قرعه کشی مطلع خواهد ساخت.
                                        صف قرعه کشی: {(++ lotterySummary.QueCount )}
                                        تعداد برندگان جاری: {(++ lotterySummary.WinnerCount)}
                                                         کانال اصلی:
                                        @focuschanneltest

                                        کانال آرشیو:
                                        @focusarchivetest
                                        
                                                    
                                        """, cancellationToken: ct);
        }
    }

    public static async Task SendLotteryRegisteredMessage(ITelegramBotClient bot, Update update, Chat chat, LotterySummaryDto lotterySummary, CancellationToken ct = default)
    {
        await bot.AnswerCallbackQuery(update.CallbackQuery!.Id, "🎉 شما با موفقیت در قرعه‌کشی Focus ثبت‌نام شدید!", cancellationToken: ct);
        await bot.SendMessage(chat, $"""
                                     🎉 شما با موفقیت در قرعه‌کشی Focus ثبت‌نام شدید!
                                     
                                     🎯 امیدواریم برنده بعدی Focus شما باشید و صدای شما برای همه پخش بشه! آماده‌اید؟ 👀
                                     
                                     🕐 قرعه‌کشی به‌زودی برگزار می‌شود و در صورت برنده شدن، به شما اطلاع داده خواهد شد.
                                     
                                     🎙️ می‌توانید از همین حالا پیام صوتی خود را ضبط و تایید کنید. در صورت پیروز شدن، فقط بیست دقیقه فرصت دارید که پیامتان را ضبط و ارسال کنید. اگر از قبل پیام گذاشته باشید، آخرین پیام صوتی‌ تایید شده شما به‌صورت **اتوماتیک** در کانال اصلی Focus منتشر خواهدشد. 
                                     
                                     
                                     🎛️ حداکثر زمان پیام صوتی: **۱۰ دقیقه**
                                     
                                     
                                     ‼️ توصیه می‌شود همین حالا پیام خود را ضبط کنید و اگر مایل به پخش آن هستید تاییدش کنید تا در صورت پیروزی در قرعه کشی شانستان از دست نرود!   
                                     
                                     
                                     📡 آدرس کانال اصلی Focus:  
                                     @focuschanneltest
                                     
                                     🗂️ آدرس کانال آرشیو:  
                                     @focusarchivetest
                                     
                                                 
                                     """, cancellationToken: ct);
    }

    public static async Task SendVoiceOnlyMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    
                                                    شما برنده شده اید 🤑😎🤩
                                                   🤗 فوکس منتظر ارسال وویس(صدا) از شماست.
                                                    اگر نیاز به ناشناس بودن دارید میتوانید از طریق منو انجام دهید 🛠
                                                    
                                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest
                                    
                                                
                                    """, cancellationToken: ct);
    }
    
    public static async Task SendWaitForMessageMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                                    در حال آماده سازی کانال اصالی هستیم.
                                                    به محض انجام، وویس شما به صورت خودکار در کانال اصلی منتشر خواهد شد
                                                    
                                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest
                                    
                                                
                                    """, cancellationToken: ct);
    }

    public static async Task SendAttemptOnLotteryAgainMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    ⏳ فرصت ارسال وویس شما به پایان رسیده است.
                                    
                                    متأسفانه به دلیل عدم دریافت پیام در بازه‌ی تعیین‌شده، امکان انتشار صدای شما فراهم نشد.
                                    
                                    📌 لطفاً توجه داشته باشید که این موضوع می‌تواند باعث اختلال در روند خدمت‌رسانی Focus و انتشار به‌موقع صدای واقعی کاربران شود.
                                    
                                    🔁 خوشبختانه شما می‌توانید **مجدداً در قرعه‌کشی شرکت کنید**.
                                    
                                    🎙️ توصیه می‌شود پس از ثبت‌نام در قرعه‌کشی، پیام صوتی خود را از همان ابتدا ضبط کنید تا در صورت برنده شدن، سیستم بتواند آن را به‌سرعت منتشر کند.
                                    
                                    ---
                                    
                                    📡 آدرس کانال اصلی Focus:  
                                    @focuschanneltest
                                    
                                    🗂️ آدرس کانال آرشیو:  
                                    @focusarchivetest
                                                
                                    """, replyMarkup: new InlineKeyboardButton[] { TelegramMessages.RegisterLottery }, cancellationToken: ct);
    }

    public static async Task SendCouldNotForwardMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    
                                                    امکان بازارسال یا forward وجود نداره 🤬😂
                                                    یک وویس از داخل خود ربات ضبط کن ❤🙏
                                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest
                                    
                                                
                                    """, cancellationToken: ct);
    }

    public static async Task SendCantConfirmVoiceMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    امکان ارسال در کانال اصلی وجود ندارد 😊🙏
                                                    کانال اصلی:
                                    @focuschanneltest

                                    کانال آرشیو:
                                    @focusarchivetest
                                    
                                                
                                    """, cancellationToken: ct);
    }

    public static async Task SendWinnerCongrats(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                    🎉 تبریک! شما برنده قرعه‌کشی Focus شده‌اید!
                                    
                                    ✨ صدای شما قراره برای همه پخش بشه! پیامتان به مدت **یک ساعت** در کانال اصلی Focus منتشر خواهد شد و پس از آن به کانال آرشیو منتقل می‌شود.
                                    
                                    🗑️ نکته مهم: شما همواره می‌توانید پیام‌های منتشرشده‌تان را از کانال‌های Focus پاک کنید.
                                    
                                    🎙️ لطفاً **تا حداکثر ۲۰ دقیقه** پس از دریافت این پیام، صدای خود را برای ما ارسال و تایید کنید.
                                    
                                    
                                    
                                    📌 آخرین پیام صوتی تایید شده شما در این صفحه در کانال اصلی منتشر خواهد شد.
                                    
                                    🎛️ حداکثر زمان پیام صوتی: **۱۰ دقیقه**
                                    
                                    ---
                                    
                                    📡 آدرس کانال اصلی Focus:  
                                    @focuschanneltest
                                    
                                    🗂️ آدرس کانال آرشیو:  
                                    @focusarchivetest
                                    
                                    """,
            // replyMarkup: new InlineKeyboardButton[] { TelegramMessages.HideUserName, TelegramMessages.HideVoice },
            cancellationToken: ct);
    }

    public static async Task SendSettingUpdateFailedMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                        بروزرسانی تنظیمات با خطا مواجه شد، لطفا دقایقی بعد مجددا تلاش فرمایید.
                                    """,
            // replyMarkup: new InlineKeyboardButton[] { TelegramMessages.HideUserName, TelegramMessages.HideVoice },
            cancellationToken: ct);
    }

    public static async Task SendSettingUpdateSuccessMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                        بروزرسانی تنظیمات با موقیت انجام گردید
                                    """,
            // replyMarkup: new InlineKeyboardButton[] { TelegramMessages.HideUserName, TelegramMessages.HideVoice },
            cancellationToken: ct);
    }

    public static async Task SendInvalidAudioDurationMessage(ITelegramBotClient bot, Chat chat, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, """
                                        مدت زمان مجاز وویس باید 10 دقیقه میباشد
                                    """,
            cancellationToken: ct);
    }

    public static async Task SendVoiceHasSharedMessage(ITelegramBotClient bot, Chat chat, string channel, CancellationToken ct = default)
    {
        await bot.SendMessage(chat, $"""
                                        🎉 صدای شما با موفقیت در کانال {channel} Focus منتشر شد!
                                     
                                     🔥 تبریک می‌گوییم! حالا صدای شما در معرض شنیده‌شدن توسط همه اعضای Focus قرار گرفته. این لحظه متعلق به شماست.
                                     
                                     🕐 پیام شما به‌مدت ۱ ساعت در کانال اصلی باقی خواهد ماند و پس از آن به کانال آرشیو منتقل خواهد شد.
                                     
                                     📌 توجه: شما در هر زمانی می‌توانید درخواست حذف پیام خود را از کانال‌های Focus ثبت کنید.
                                     
                                     🎧 اگر دوست دارید بازخورد مخاطبان را ببینید، همین حالا به کانال سر بزنید!
                                     
                                     ---
                                     
                                     📡 آدرس کانال اصلی Focus:  
                                     @focuschanneltest
                                     
                                     🗂️ آدرس کانال آرشیو:  
                                     @focusarchivetest
                                     """,
            cancellationToken: ct);
    }
}