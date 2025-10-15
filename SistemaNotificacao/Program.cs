using SistemaNotificacao;

Notificacao[] notificacoes = new Notificacao[3];

notificacoes[0] = new Email();
notificacoes[1] = new SMS();
notificacoes[2] = new PushNotification();

foreach (var notificacao in notificacoes) //PARA CADA ELEMENTO DO MEU VETOR FAÇA 
{
    notificacao.Enviar("Olá, esta é uma mensagem de notificação.");
}