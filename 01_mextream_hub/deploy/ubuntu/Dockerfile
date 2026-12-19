FROM mcr.microsoft.com/dotnet/aspnet:10.0

ENV TZ=UTC \
    DOTNET_RUNNING_IN_CONTAINER=true \
    HOME=/var/lib/mextream \
    ASPNETCORE_URLS=https://+:5081 \
    ASPNETCORE_Kestrel__Certificates__Default__Path=/etc/mextream/tls/fullchain.pem \
    ASPNETCORE_Kestrel__Certificates__Default__KeyPath=/etc/mextream/tls/privkey.pem

RUN groupadd --gid 10001 mextream \
    && useradd --uid 10001 --gid 10001 --home-dir /var/lib/mextream --shell /usr/sbin/nologin --no-create-home mextream \
    && mkdir -p /opt/mextream/hub/releases /opt/mextream/hub/current /etc/mextream/tls /var/lib/mextream/backups \
    && chown -R 10001:10001 /opt/mextream /etc/mextream /var/lib/mextream \
    && chmod 750 /opt/mextream/hub /etc/mextream /var/lib/mextream

WORKDIR /opt/mextream/hub
USER mextream
EXPOSE 5081
ENTRYPOINT ["/bin/sh", "-c"]
CMD ["exec dotnet /opt/mextream/hub/current/MeXtream.Hub.dll"]
